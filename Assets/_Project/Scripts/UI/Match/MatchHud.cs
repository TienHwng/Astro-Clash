using System;
using System.Text;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Match timer, result screen and Play Again button. Built in code so no scene changes are needed;
// MatchManager adds this component to itself.
public class MatchHud : MonoBehaviour {
	private static readonly Color WinColor = new Color(0.4f, 1f, 0.5f);
	private static readonly Color LoseColor = new Color(1f, 0.4f, 0.4f);
	private static readonly Color NeutralColor = Color.white;
	private static readonly Color UrgentColor = new Color(1f, 0.35f, 0.35f);

	private TextMeshProUGUI timerText;
	private GameObject resultPanel;
	private TextMeshProUGUI resultTitle;
	private TextMeshProUGUI scoreboardText;
	private Button playAgainButton;
	private TextMeshProUGUI playAgainLabel;

	private GameObject connectionLostPanel;
	private TextMeshProUGUI connectionLostMessage;
	private TextMeshProUGUI toastText;
	private float toastHideAt;
	private bool leaving;
	private NetworkManager subscribedNetworkManager;

	private MatchSnapshot snapshot;
	private float snapshotReceivedAt;

	private void Awake() {
		EnsureEventSystem();
		BuildUi();
	}

	private void Start() {
		subscribedNetworkManager = NetworkManager.Singleton;
		if (subscribedNetworkManager != null) {
			subscribedNetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
		}
	}

	private void OnDestroy() {
		if (subscribedNetworkManager != null) {
			subscribedNetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
		}
	}

	private void OnEnable() {
		MatchManager.StateChanged += OnStateChanged;
	}

	private void OnDisable() {
		MatchManager.StateChanged -= OnStateChanged;
	}

	private void OnStateChanged(MatchSnapshot newSnapshot) {
		snapshot = newSnapshot;
		snapshotReceivedAt = Time.unscaledTime;
		RefreshResultPanel();
	}

	private void Update() {
		if (toastText.gameObject.activeSelf && Time.unscaledTime >= toastHideAt) {
			toastText.gameObject.SetActive(false);
		}

		if (snapshot == null) {
			timerText.text = string.Empty;
			return;
		}

		float timeLeft = snapshot.timeLeft;
		if (snapshot.phase == MatchPhase.Playing) {
			timeLeft = Mathf.Max(0f, timeLeft - (Time.unscaledTime - snapshotReceivedAt));
		}

		int totalSeconds = Mathf.CeilToInt(timeLeft);
		timerText.text = $"{totalSeconds / 60}:{totalSeconds % 60:00}";
		timerText.color = snapshot.phase == MatchPhase.Playing && totalSeconds <= 10 ? UrgentColor : NeutralColor;
	}

	private void RefreshResultPanel() {
		bool ended = snapshot != null && snapshot.phase == MatchPhase.Ended;
		resultPanel.SetActive(ended);
		if (!ended) return;

		NetworkManager nm = NetworkManager.Singleton;
		ulong localId = nm != null ? nm.LocalClientId : ulong.MaxValue;

		if (snapshot.playerIds.Length <= 1) {
			resultTitle.text = "TIME UP";
			resultTitle.color = NeutralColor;
		} else if (snapshot.winnerId == MatchSnapshot.NoWinner) {
			resultTitle.text = "DRAW";
			resultTitle.color = NeutralColor;
		} else if (snapshot.winnerId == localId) {
			resultTitle.text = "YOU WIN!";
			resultTitle.color = WinColor;
		} else {
			resultTitle.text = "YOU LOSE";
			resultTitle.color = LoseColor;
		}

		scoreboardText.text = BuildScoreboard(localId);

		bool isHost = nm != null && nm.IsServer;
		playAgainButton.gameObject.SetActive(isHost);
		playAgainLabel.text = "Play Again";
		resultPanel.transform.Find("WaitingLabel").gameObject.SetActive(!isHost);
	}

	private string BuildScoreboard(ulong localId) {
		int count = snapshot.playerIds.Length;
		ulong[] ids = (ulong[])snapshot.playerIds.Clone();
		int[] kills = (int[])snapshot.kills.Clone();
		Array.Sort(kills, ids);
		Array.Reverse(kills);
		Array.Reverse(ids);

		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < count; i++) {
			string name = ids[i] == localId ? "You" : $"Player {ids[i]}";
			sb.AppendLine($"{name}: {kills[i]} kills");
		}
		return sb.ToString();
	}

	private void OnClientDisconnected(ulong clientId) {
		if (leaving) return;

		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null) return;

		// Our own link to the host dropped (host quit, Wi-Fi lost, transport timeout).
		if (!nm.IsServer && clientId == nm.LocalClientId) {
			string reason = nm.DisconnectReason;
			connectionLostMessage.text = string.IsNullOrEmpty(reason) ? "Lost connection to the host." : reason;
			connectionLostPanel.SetActive(true);
			return;
		}

		// Someone else left; the match carries on.
		ShowToast($"Player {clientId} left the match");
	}

	private void ShowToast(string message) {
		toastText.text = message;
		toastText.gameObject.SetActive(true);
		toastHideAt = Time.unscaledTime + 4f;
	}

	// Leave the dead session and go back to the lobby scene.
	private void OnBackClicked() {
		leaving = true;

		if (GameSessionManager.Instance != null) GameSessionManager.Instance.QuitGame();
		if (LobbyManager.Instance != null) LobbyManager.Instance.LeaveLobby();

		NetworkManager nm = NetworkManager.Singleton;
		if (nm != null && nm.IsListening) nm.Shutdown();

		// Builds that ship without the lobby (it is disabled in Build Settings) return to the current scene's start screen.
		string targetScene = Application.CanStreamedLevelBeLoaded(SceneName.LobbyScene.ToString())
			? SceneName.LobbyScene.ToString()
			: SceneManager.GetActiveScene().name;
		SceneManager.LoadScene(targetScene);
	}

	private void OnPlayAgainClicked() {
		if (MatchManager.Instance == null) return;
		MatchManager.Instance.ServerRestartMatch();
	}

	public static void EnsureEventSystem() {
		if (FindFirstObjectByType<EventSystem>() != null) return;

		GameObject go = new GameObject("EventSystem");
		go.AddComponent<EventSystem>();
		go.AddComponent<InputSystemUIInputModule>();
	}

	private void BuildUi() {
		GameObject canvasGo = new GameObject("MatchHudCanvas");
		canvasGo.transform.SetParent(transform, false);

		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 100;

		CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;
		canvasGo.AddComponent<GraphicRaycaster>();

		timerText = CreateText("Timer", canvasGo.transform, 72, TextAlignmentOptions.Center);
		RectTransform timerRect = timerText.rectTransform;
		timerRect.anchorMin = timerRect.anchorMax = new Vector2(0.5f, 1f);
		timerRect.pivot = new Vector2(0.5f, 1f);
		timerRect.anchoredPosition = new Vector2(0f, -30f);
		timerRect.sizeDelta = new Vector2(400f, 100f);
		timerText.raycastTarget = false;

		resultPanel = new GameObject("ResultPanel", typeof(RectTransform), typeof(Image));
		resultPanel.transform.SetParent(canvasGo.transform, false);
		RectTransform panelRect = (RectTransform)resultPanel.transform;
		panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
		panelRect.sizeDelta = new Vector2(700f, 600f);
		resultPanel.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.1f, 0.96f);

		resultTitle = CreateText("Title", resultPanel.transform, 96, TextAlignmentOptions.Center);
		SetRect(resultTitle.rectTransform, new Vector2(0f, 120f), new Vector2(660f, 140f), 0.5f, 1f);
		resultTitle.rectTransform.anchoredPosition = new Vector2(0f, -30f);

		scoreboardText = CreateText("Scoreboard", resultPanel.transform, 44, TextAlignmentOptions.Center);
		SetRect(scoreboardText.rectTransform, Vector2.zero, new Vector2(660f, 260f), 0.5f, 0.5f);
		scoreboardText.rectTransform.anchoredPosition = new Vector2(0f, 10f);

		GameObject buttonGo = new GameObject("PlayAgainButton", typeof(RectTransform), typeof(Image), typeof(Button));
		buttonGo.transform.SetParent(resultPanel.transform, false);
		RectTransform buttonRect = (RectTransform)buttonGo.transform;
		SetRect(buttonRect, Vector2.zero, new Vector2(360f, 100f), 0.5f, 0f);
		buttonRect.anchoredPosition = new Vector2(0f, 60f);
		buttonGo.GetComponent<Image>().color = new Color(0.2f, 0.55f, 1f);
		playAgainButton = buttonGo.GetComponent<Button>();
		playAgainButton.onClick.AddListener(OnPlayAgainClicked);

		playAgainLabel = CreateText("Label", buttonGo.transform, 48, TextAlignmentOptions.Center);
		playAgainLabel.rectTransform.anchorMin = Vector2.zero;
		playAgainLabel.rectTransform.anchorMax = Vector2.one;
		playAgainLabel.rectTransform.offsetMin = playAgainLabel.rectTransform.offsetMax = Vector2.zero;
		playAgainLabel.raycastTarget = false;

		TextMeshProUGUI waiting = CreateText("WaitingLabel", resultPanel.transform, 40, TextAlignmentOptions.Center);
		SetRect(waiting.rectTransform, Vector2.zero, new Vector2(660f, 100f), 0.5f, 0f);
		waiting.rectTransform.anchoredPosition = new Vector2(0f, 60f);
		waiting.text = "Waiting for host...";
		waiting.color = new Color(1f, 1f, 1f, 0.7f);

		resultPanel.SetActive(false);

		toastText = CreateText("Toast", canvasGo.transform, 40, TextAlignmentOptions.Center);
		SetRect(toastText.rectTransform, new Vector2(0f, -150f), new Vector2(900f, 70f), 0.5f, 1f);
		toastText.color = new Color(1f, 0.85f, 0.4f);
		toastText.raycastTarget = false;
		toastText.gameObject.SetActive(false);

		// Built last so it draws above everything else.
		connectionLostPanel = new GameObject("ConnectionLostPanel", typeof(RectTransform), typeof(Image));
		connectionLostPanel.transform.SetParent(canvasGo.transform, false);
		RectTransform lostRect = (RectTransform)connectionLostPanel.transform;
		lostRect.anchorMin = Vector2.zero;
		lostRect.anchorMax = Vector2.one;
		lostRect.offsetMin = lostRect.offsetMax = Vector2.zero;
		connectionLostPanel.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.1f, 0.97f);

		TextMeshProUGUI lostTitle = CreateText("Title", connectionLostPanel.transform, 80, TextAlignmentOptions.Center);
		SetRect(lostTitle.rectTransform, new Vector2(0f, 120f), new Vector2(1400f, 120f), 0.5f, 0.5f);
		lostTitle.text = "CONNECTION LOST";
		lostTitle.color = LoseColor;

		connectionLostMessage = CreateText("Message", connectionLostPanel.transform, 44, TextAlignmentOptions.Center);
		SetRect(connectionLostMessage.rectTransform, new Vector2(0f, 10f), new Vector2(1400f, 120f), 0.5f, 0.5f);

		GameObject backGo = new GameObject("BackButton", typeof(RectTransform), typeof(Image), typeof(Button));
		backGo.transform.SetParent(connectionLostPanel.transform, false);
		SetRect((RectTransform)backGo.transform, new Vector2(0f, -140f), new Vector2(420f, 100f), 0.5f, 0.5f);
		backGo.GetComponent<Image>().color = new Color(0.2f, 0.55f, 1f);
		backGo.GetComponent<Button>().onClick.AddListener(OnBackClicked);

		TextMeshProUGUI backLabel = CreateText("Label", backGo.transform, 48, TextAlignmentOptions.Center);
		backLabel.rectTransform.anchorMin = Vector2.zero;
		backLabel.rectTransform.anchorMax = Vector2.one;
		backLabel.rectTransform.offsetMin = backLabel.rectTransform.offsetMax = Vector2.zero;
		backLabel.text = "Back to Lobby";
		backLabel.raycastTarget = false;

		connectionLostPanel.SetActive(false);
	}

	private static TextMeshProUGUI CreateText(string name, Transform parent, float size, TextAlignmentOptions alignment) {
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
		text.fontSize = size;
		text.alignment = alignment;
		text.color = NeutralColor;
		return text;
	}

	private static void SetRect(RectTransform rect, Vector2 position, Vector2 size, float anchorX, float anchorY) {
		rect.anchorMin = rect.anchorMax = new Vector2(anchorX, anchorY);
		rect.pivot = new Vector2(anchorX, anchorY);
		rect.anchoredPosition = position;
		rect.sizeDelta = size;
	}
}
