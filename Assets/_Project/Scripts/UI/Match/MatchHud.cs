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
	private static readonly Color NeutralColor = Color.white;
	private const float TimerPixel = 7f;

	// Result window: 40 margins, a 900 column on the left, a 30 gap, the career card on the right.
	private const float ResultWidth = 1640f;
	private const float LeftColumnWidth = 900f;
	private const float LeftColumnX = -ResultWidth / 2f + 40f + LeftColumnWidth / 2f;
	private const float CareerColumnWidth = ResultWidth - 80f - LeftColumnWidth - 30f;
	private const float CareerColumnX = ResultWidth / 2f - 40f - CareerColumnWidth / 2f;

	private Image timerText;
	private Image timerPlate;
	private string shownTimer;
	private bool shownUrgent;
	private GameObject resultPanel;
	private Image resultTitle;
	private TextMeshProUGUI scoreboardText;
	private PixelButton playAgainButton;
	private PixelButton nextRoundButton;
	private PixelButton leaveButton;
	private TextMeshProUGUI resultSubtitle;
	private Image winnerShipLeft;
	private Image winnerShipRight;
	private UiFireworks fireworks;
	private GameObject waitingLabel;
	private TextMeshProUGUI waitingText;
	private PixelButton readyButton;
	private bool shownReady;
	private string shownRematch;
	private Image statsTitle;
	private TextMeshProUGUI statsReason;
	private TextMeshProUGUI statsLine;
	private PilotRankCard careerCard;
	private bool careerRecorded;   // this match's XP is in; cleared when the next match starts

	private GameObject connectionLostPanel;

	// True while the HOST LEFT panel is up, so other screens stay out of its way (GameMenu's LAN window).
	public static bool ConnectionLostShown { get; private set; }

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetConnectionLost() {
		ConnectionLostShown = false;
	}
	private TextMeshProUGUI connectionLostMessage;
	private TextMeshProUGUI connectionLostCountdown;
	private string connectionLostReason;
	private float autoLeaveAt;
	private const float HostLeftSeconds = 6f;
	private TextMeshProUGUI toastText;
	private float toastHideAt;
	private bool leaving;
	private NetworkManager subscribedNetworkManager;

	// Tips shown at the start of the first few matches on this device.
	private const string TipsShownKey = "Tips.MatchesShown";
	private const int TipsForMatches = 3;
	private const float TipSeconds = 4f;
	private static readonly string[] Tips = {
		"Shoot behind you to fly forward - every shot pushes your ship back.",
		"Drag DASH to aim, let go to dash; tap it to dash straight ahead.",
		"Fly over items to pick them up, then press POWER to use them.",
	};
	private TextMeshProUGUI tipText;
	private int tipIndex = -1;
	private float nextTipAt;
	private bool tipsChecked;

	// Start countdown (3, 2, 1, FIGHT!) and kill-streak banners, big in the middle of the screen.
	private Image bigText;
	private string shownBigText;
	private float fightHideAt;
	private Image streakText;
	private float streakHideAt;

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
		ConnectionLostShown = false;
		if (subscribedNetworkManager != null) {
			subscribedNetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;
		}
	}

	private void OnEnable() {
		MatchManager.StateChanged += OnStateChanged;
		MatchManager.StreakHappened += OnStreak;
	}

	private void OnDisable() {
		MatchManager.StateChanged -= OnStateChanged;
		MatchManager.StreakHappened -= OnStreak;
	}

	private void OnStateChanged(MatchSnapshot newSnapshot) {
		snapshot = newSnapshot;

		// The first time a match starts here, decide whether this player still gets beginner tips.
		if (!tipsChecked && newSnapshot.phase == MatchPhase.Playing) {
			tipsChecked = true;
			int shown = PlayerPrefs.GetInt(TipsShownKey, 0);
			if (shown < TipsForMatches) {
				PlayerPrefs.SetInt(TipsShownKey, shown + 1);
				PlayerPrefs.Save();
				tipIndex = 0;
				nextTipAt = Time.unscaledTime + 1f; // a moment after the match starts
			}
		}
		snapshotReceivedAt = Time.time; // game time, so a paused practice match does not tick down
		if (newSnapshot.phase == MatchPhase.Playing) careerRecorded = false;
		RefreshResultPanel();
	}

	private void Update() {
		if (toastText.gameObject.activeSelf && Time.unscaledTime >= toastHideAt) {
			toastText.gameObject.SetActive(false);
		}
		UpdateConnectionLost();
		if (resultPanel.activeSelf) UpdateRematch();
		UpdateTips();
		UpdateCountdown();
		if (streakText.gameObject.activeSelf && Time.unscaledTime >= streakHideAt) streakText.gameObject.SetActive(false);

		if (snapshot == null) {
			timerPlate.gameObject.SetActive(false);
			return;
		}
		timerPlate.gameObject.SetActive(true);

		string text;
		bool urgent;
		if (snapshot.mode == MatchMode.Classic) {
			// Classic has no clock; show which round this is instead.
			text = snapshot.suddenDeath && snapshot.phase == MatchPhase.Playing ? "SUDDEN DEATH" : Loc.F("ROUND {0}", Mathf.Max(1, snapshot.round));
			urgent = snapshot.suddenDeath;
		} else {
			float timeLeft = snapshot.timeLeft;
			if (snapshot.phase == MatchPhase.Playing) {
				timeLeft = Mathf.Max(0f, timeLeft - (Time.time - snapshotReceivedAt));
			}

			int totalSeconds = Mathf.CeilToInt(timeLeft);
			text = $"{totalSeconds / 60}:{totalSeconds % 60:00}";
			urgent = snapshot.phase == MatchPhase.Playing && totalSeconds <= 10;
		}
		if (text != shownTimer || urgent != shownUrgent) {
			shownTimer = text;
			shownUrgent = urgent;
			Color top = urgent ? PixelUI.Red : PixelUI.Text;
			Color bottom = urgent ? Color.Lerp(PixelUI.Red, PixelUI.Orange, 0.5f) : PixelUI.Cyan;
			float pixel = snapshot.mode == MatchMode.Classic ? TimerPixel * 0.7f : TimerPixel;
			PixelUI.SetPixelText(timerText, text, pixel, top, bottom);
			timerPlate.rectTransform.sizeDelta = new Vector2(Mathf.Max(300f, timerText.rectTransform.sizeDelta.x + 60f), 110f);
		}
	}

	// 3, 2, 1 while ships are held, then FIGHT! for a moment once they are let go.
	private void UpdateCountdown() {
		string text = null;
		if (snapshot != null && snapshot.phase == MatchPhase.Playing) {
			float left = snapshot.countdown - (Time.time - snapshotReceivedAt);
			if (left > 0f) {
				text = Mathf.CeilToInt(left).ToString();
				fightHideAt = Time.time + 0.8f + left;
			} else if (Time.time < fightHideAt) {
				text = "FIGHT!";
			}
		}

		bigText.gameObject.SetActive(text != null);
		if (text == null || text == shownBigText) return;
		shownBigText = text;
		bool fight = text == "FIGHT!";
		PixelUI.SetPixelText(bigText, text, fight ? 16f : 22f, fight ? PixelUI.Yellow : PixelUI.Text, fight ? PixelUI.Orange : PixelUI.Cyan);
	}

	private void OnStreak(ulong playerId, int count) {
		string name = MatchManager.LatestSnapshot != null ? MatchManager.LatestSnapshot.NameOf(playerId) : Bots.DisplayName(playerId);
		string call = Loc.T(count == 2 ? "DOUBLE KILL" : count == 3 ? "TRIPLE KILL" : Loc.F("{0} IN A ROW", count));
		// The pixel font only has plain letters, so show the name in it only when it fits that set.
		string label = IsPixelFriendly(name) ? $"{name}: {call}" : call;
		PixelUI.SetPixelText(streakText, label, 7f, PixelUI.Yellow, PixelUI.Red);
		streakText.gameObject.SetActive(true);
		streakHideAt = Time.unscaledTime + 2.2f;
	}

	// The big countdown and streak banners sit in the middle of the screen, where the in-match MENU opens.
	// They get their own canvas layer under the menu (95) and above the on-screen controls (90).
	private const int BannerSortingOrder = 92;

	private static void DrawBelowGameMenu(GameObject banner) {
		Canvas canvas = banner.AddComponent<Canvas>();
		canvas.overrideSorting = true;
		canvas.sortingOrder = BannerSortingOrder;
	}

	private static bool IsPixelFriendly(string text) {
		foreach (char c in text) {
			if (!(c >= 'a' && c <= 'z') && !(c >= 'A' && c <= 'Z') && !(c >= '0' && c <= '9') && c != ' ' && c != '-' && c != '.') return false;
		}
		return text.Length <= 16;
	}

	private void UpdateTips() {
		if (tipIndex < 0) return;
		if (ControlHintOverlay.IsOpen) {
			// Wait for the control guide to close, then start the tips a moment later.
			nextTipAt = Time.unscaledTime + 1f;
			tipText.gameObject.SetActive(false);
			return;
		}
		if (Time.unscaledTime < nextTipAt) return;

		if (tipIndex >= Tips.Length || (snapshot != null && snapshot.phase == MatchPhase.Ended)) {
			tipText.gameObject.SetActive(false);
			tipIndex = -1;
			return;
		}
		tipText.text = Loc.T(Tips[tipIndex]);
		tipText.gameObject.SetActive(true);
		tipIndex++;
		nextTipAt = Time.unscaledTime + TipSeconds;
	}

	private void RefreshResultPanel() {
		bool ended = snapshot != null && snapshot.phase == MatchPhase.Ended;
		resultPanel.SetActive(ended);
		if (!ended) return;

		NetworkManager nm = NetworkManager.Singleton;
		ulong localId = nm != null ? nm.LocalClientId : ulong.MaxValue;

		bool classic = snapshot.mode == MatchMode.Classic;
		bool roundOnly = classic && !snapshot.matchOver;

		if (!classic && snapshot.playerIds.Length <= 1) {
			PixelUI.SetPixelText(resultTitle, "TIME UP", 11f, PixelUI.Text, PixelUI.Cyan);
		} else if (snapshot.winnerId == MatchSnapshot.NoWinner) {
			PixelUI.SetPixelText(resultTitle, roundOnly ? "NO SURVIVOR" : "DRAW", 11f, PixelUI.Text, PixelUI.Muted);
		} else if (snapshot.winnerId == localId) {
			PixelUI.SetPixelText(resultTitle, roundOnly ? "ROUND WON!" : "YOU WIN!", 11f, PixelUI.Yellow, PixelUI.Green);
		} else {
			PixelUI.SetPixelText(resultTitle, roundOnly ? "ROUND LOST" : "YOU LOSE", 11f, PixelUI.Red, PixelUI.Purple);
		}

		resultSubtitle.text = classic
			? (snapshot.matchOver ? Loc.F("Match won after {0} rounds", snapshot.round)
				: snapshot.suddenDeath ? Loc.F("Tied at {0} points  -  SUDDEN DEATH next round, only the tied players fly", MatchRules.TargetScore)
				: snapshot.winnerId != MatchSnapshot.NoWinner
					? Loc.F("Round {0} went to {1}  -  first to {2} points wins", snapshot.round, snapshot.NameOf(snapshot.winnerId), MatchRules.TargetScore)
					: Loc.F("Round {0} over  -  first to {1} points wins", snapshot.round, MatchRules.TargetScore))
			: Loc.T("Quick Match  -  most kills wins");
		scoreboardText.text = BuildScoreboard(localId, classic ? "pts" : "kills");
		RefreshStats(classic);
		RefreshCareer(localId);

		// The winner's ship beside the title, and fireworks when somebody actually won.
		ShipNetwork winnerShip = snapshot.winnerId != MatchSnapshot.NoWinner ? ShipNetwork.Find(snapshot.winnerId) : null;
		bool showWinner = winnerShip != null;
		winnerShipLeft.gameObject.SetActive(showWinner);
		winnerShipRight.gameObject.SetActive(showWinner);
		if (showWinner) {
			Sprite sprite = ShipSkins.Get(winnerShip.SkinIndex);
			winnerShipLeft.sprite = sprite;
			winnerShipRight.sprite = sprite;
		}
		fireworks.enabled = snapshot.winnerId != MatchSnapshot.NoWinner;

		// Host: PLAY AGAIN, NEXT ROUND (Classic, while nobody has won yet), LEAVE. Others: READY and LEAVE.
		bool isHost = nm != null && nm.IsServer;
		playAgainButton.gameObject.SetActive(isHost);
		nextRoundButton.gameObject.SetActive(isHost && roundOnly);
		readyButton.gameObject.SetActive(!isHost);
		shownRematch = null;
		UpdateRematch();
		LayoutResultButtons();
	}

	// The line above the buttons: for the host, how many players asked for a rematch; for everyone else,
	// whether they have pressed READY yet.
	private void UpdateRematch() {
		NetworkManager nm = NetworkManager.Singleton;
		bool isHost = nm != null && nm.IsServer;

		string text;
		if (isHost) {
			text = RematchVotes.Total > 0 && RematchVotes.ReadyCount > 0
				? Loc.F("{0} of {1} players want a rematch", RematchVotes.ReadyCount, RematchVotes.Total)
				: null;
		} else {
			text = Loc.T(RematchVotes.LocalReady ? "You are ready. Waiting for the host..." : "Waiting for host...");
		}

		waitingLabel.SetActive(text != null);
		if (text != null && text != shownRematch) {
			shownRematch = text;
			waitingText.text = text;
			waitingText.color = isHost ? PixelUI.Green : PixelUI.Muted;
		}

		if (!isHost && RematchVotes.LocalReady != shownReady) {
			shownReady = RematchVotes.LocalReady;
			readyButton.SetInteractable(!shownReady);
		}
	}

	// Centres whichever of PLAY AGAIN / NEXT ROUND / LEAVE are visible along the bottom of the result window.
	private void LayoutResultButtons() {
		PixelButton[] buttons = { playAgainButton, nextRoundButton, readyButton, leaveButton };
		const float width = 290f;
		const float gap = 20f;

		int visible = 0;
		foreach (PixelButton button in buttons) {
			if (button.gameObject.activeSelf) visible++;
		}

		float x = -(visible * width + (visible - 1) * gap) / 2f + width / 2f;
		foreach (PixelButton button in buttons) {
			if (!button.gameObject.activeSelf) continue;
			PixelUI.Place(button.Rect, new Vector2(0.5f, 0f), new Vector2(x, 40f), new Vector2(width, 96f));
			button.Rect.pivot = new Vector2(0.5f, 0f);
			x += width + gap;
		}
	}

	// This player's own numbers and a title, so there is something to beat next time.
	private void RefreshStats(bool classic) {
		string title = MatchStats.Title(out string reason);
		PixelUI.SetPixelText(statsTitle, title, 5f, PixelUI.Yellow, PixelUI.Orange);
		statsReason.text = Loc.T(reason);

		PowerUpType favourite = MatchStats.FavouriteItem(out int uses);
		string item = favourite == PowerUpType.None ? Loc.T("no items") : $"{Loc.T(MatchStats.ItemName(favourite))} x{uses}";
		string accuracy = MatchStats.Shots > 0 ? $"{Mathf.RoundToInt(MatchStats.Accuracy * 100f)}%" : "-";
		string scope = Loc.T(classic ? "This match" : "You");
		statsLine.text = Loc.F("{0}:  {1} kills   {2} deaths   {3} accuracy   {4}", scope, MatchStats.Kills, MatchStats.Deaths, accuracy, item);
	}

	// The pilot rank card beside the scoreboard. A finished match (Quick Match, or Classic's last round) is
	// recorded once and its XP plays in; between Classic rounds the card only says the XP is still to come.
	private void RefreshCareer(ulong localId) {
		if (!snapshot.matchOver) {
			if (!careerRecorded) careerCard.ShowPending(Loc.T("XP is added when the match ends."));
			return;
		}
		if (careerRecorded) return;
		careerRecorded = true;
		bool won = snapshot.playerIds.Length > 1 && snapshot.winnerId == localId;
		careerCard.Play(PilotCareer.RecordMatch(snapshot.mode, won, snapshot.playerIds.Length));
	}

	private string BuildScoreboard(ulong localId, string unit) {
		int count = snapshot.playerIds.Length;
		ulong[] ids = (ulong[])snapshot.playerIds.Clone();
		int[] kills = (int[])snapshot.kills.Clone();
		Array.Sort(kills, ids);
		Array.Reverse(kills);
		Array.Reverse(ids);

		// Rank, name, and the score in its own column: the leader in gold, you in cyan. Equal scores share a rank.
		string unitLabel = Loc.T(unit);
		StringBuilder sb = new StringBuilder();
		int rank = 0;
		for (int i = 0; i < count; i++) {
			if (i == 0 || kills[i] != kills[i - 1]) rank = i + 1;
			bool you = ids[i] == localId;
			string name = you ? Loc.F("{0} (you)", snapshot.NameOf(ids[i])) : snapshot.NameOf(ids[i]);
			string color = you ? "#4fc3e6" : rank == 1 && kills[i] > 0 ? "#ffd166" : "#e8eef7";
			sb.AppendLine($"<color={color}>{rank}.  {name}<pos=72%>{kills[i]} {unitLabel}</color>");
		}
		return sb.ToString();
	}

	private void OnClientDisconnected(ulong clientId) {
		if (leaving || SessionExit.IsLeaving) return;

		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null) return;

		// Our own link to the host dropped (host quit, Wi-Fi lost, transport timeout).
		if (!nm.IsServer && clientId == nm.LocalClientId) {
			string reason = nm.DisconnectReason;
			connectionLostReason = string.IsNullOrEmpty(reason) ? "The host left the match, or the connection dropped." : reason;
			connectionLostMessage.text = Loc.T(connectionLostReason);
			autoLeaveAt = Time.unscaledTime + HostLeftSeconds;
			connectionLostPanel.SetActive(true);
			ConnectionLostShown = true;
			return;
		}

		// Someone else left; the match carries on.
		string name = snapshot != null ? snapshot.NameOf(clientId) : $"Player {clientId}";
		ShowToast(Loc.F("{0} left the match", name));
	}

	// Nobody has to tap anything: after a few seconds everyone is taken back to the lobby.
	private void UpdateConnectionLost() {
		if (!connectionLostPanel.activeSelf || leaving) return;
		float left = autoLeaveAt - Time.unscaledTime;
		if (left <= 0f) {
			OnBackClicked();
			return;
		}
		connectionLostCountdown.text = Loc.F("Back to the lobby in {0}...", Mathf.CeilToInt(left));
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

		SessionExit.Leave();
	}

	private void OnNextRoundClicked() {
		if (MatchManager.Instance == null) return;
		MatchManager.Instance.ServerNextRound();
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
		RectTransform screen = PixelUI.CreateScreen(transform, "MatchHudCanvas", 100);
		Transform canvas = screen.parent;

		// Timer on a small plate at the top centre.
		timerPlate = PixelUI.Frame(screen, "TimerPlate", new Color(0.09f, 0.12f, 0.2f, 0.85f), PixelUI.Border);
		PixelUI.Place(timerPlate.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(300f, 110f));
		timerPlate.raycastTarget = false;
		timerText = PixelUI.PixelText(timerPlate.rectTransform, "2:00", TimerPixel, PixelUI.Text, PixelUI.Cyan);
		PixelUI.Place(timerText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, timerText.rectTransform.sizeDelta);
		timerPlate.gameObject.SetActive(false);

		// Result screen
		RectTransform result = PixelUI.NewRect(canvas, "ResultPanel");
		PixelUI.Stretch(result);
		PixelUI.Fill(result, "Dim", new Color(0f, 0f, 0f, 0.55f));
		resultPanel = result.gameObject;

		// Wide enough for two columns under the title: scoreboard and your numbers on the left, the pilot rank
		// card on the right.
		RectTransform window = PixelUI.Window(result, "ResultWindow", "RESULTS", new Vector2(ResultWidth, 950f), PixelUI.Yellow);
		resultTitle = PixelUI.PixelText(window, "DRAW", 11f, PixelUI.Text, PixelUI.Muted);
		PixelUI.Place(resultTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -130f), resultTitle.rectTransform.sizeDelta);

		winnerShipLeft = PixelUI.NewRect(window, "WinnerShipLeft").gameObject.AddComponent<Image>();
		winnerShipRight = PixelUI.NewRect(window, "WinnerShipRight").gameObject.AddComponent<Image>();
		foreach (Image ship in new[] { winnerShipLeft, winnerShipRight }) {
			ship.preserveAspect = true;
			ship.raycastTarget = false;
			ship.gameObject.SetActive(false);
		}
		PixelUI.Place(winnerShipLeft.rectTransform, new Vector2(0.5f, 1f), new Vector2(-400f, -115f), new Vector2(140f, 140f));
		PixelUI.Place(winnerShipRight.rectTransform, new Vector2(0.5f, 1f), new Vector2(400f, -115f), new Vector2(140f, 140f));
		winnerShipLeft.rectTransform.localEulerAngles = new Vector3(0f, 0f, -20f);
		winnerShipRight.rectTransform.localEulerAngles = new Vector3(0f, 0f, 20f);

		fireworks = window.gameObject.AddComponent<UiFireworks>();
		fireworks.enabled = false;

		resultSubtitle = PixelUI.Label(window, string.Empty, 30f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(resultSubtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -255f), new Vector2(ResultWidth - 200f, 44f));

		Image board = PixelUI.Frame(window, "Scoreboard", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(board.rectTransform, new Vector2(0.5f, 1f), new Vector2(LeftColumnX, -310f), new Vector2(LeftColumnWidth, 260f));
		scoreboardText = PixelUI.Label(board.rectTransform, string.Empty, 38f, PixelUI.Text, TextAlignmentOptions.MidlineLeft);
		PixelUI.Stretch(scoreboardText.rectTransform, 20f);
		scoreboardText.margin = new Vector4(50f, 0f, 30f, 0f);

		// Your own numbers under the scoreboard.
		Image stats = PixelUI.Frame(window, "Stats", PixelUI.PanelLight, PixelUI.Border);
		PixelUI.Place(stats.rectTransform, new Vector2(0.5f, 1f), new Vector2(LeftColumnX, -585f), new Vector2(LeftColumnWidth, 150f));
		statsTitle = PixelUI.PixelText(stats.rectTransform, "ROOKIE", 5f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(statsTitle.rectTransform, new Vector2(0f, 1f), new Vector2(30f, -22f), statsTitle.rectTransform.sizeDelta);
		statsReason = PixelUI.Label(stats.rectTransform, string.Empty, 26f, PixelUI.Muted, TextAlignmentOptions.Right);
		PixelUI.Place(statsReason.rectTransform, new Vector2(1f, 1f), new Vector2(-30f, -26f), new Vector2(480f, 40f));
		statsLine = PixelUI.Label(stats.rectTransform, string.Empty, 30f, PixelUI.Text, TextAlignmentOptions.Left);
		PixelUI.Place(statsLine.rectTransform, new Vector2(0f, 0f), new Vector2(30f, 22f), new Vector2(840f, 44f));

		// Pilot rank and this match's XP, the same height as the scoreboard and stats together.
		careerCard = PilotRankCard.BuildResults(window, new Vector2(CareerColumnX, -310f), new Vector2(CareerColumnWidth, 425f));
		careerCard.Fireworks = fireworks;

		playAgainButton = PixelUI.Button(window, "PLAY AGAIN", new Vector2(290f, 96f), PixelUI.Green, OnPlayAgainClicked, 4f);
		nextRoundButton = PixelUI.Button(window, "NEXT ROUND", new Vector2(290f, 96f), PixelUI.Orange, OnNextRoundClicked, 4f);
		readyButton = PixelUI.Button(window, "READY", new Vector2(290f, 96f), PixelUI.Green, RematchVotes.SendReady, 4f);
		leaveButton = PixelUI.Button(window, "LEAVE", new Vector2(290f, 96f), PixelUI.Red, SessionExit.Leave, 4f);

		TextMeshProUGUI waiting = PixelUI.Label(window, "Waiting for host...", 32f, PixelUI.Muted, TextAlignmentOptions.Center);
		waiting.gameObject.name = "WaitingLabel";
		PixelUI.Place(waiting.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(700f, 44f));
		waitingLabel = waiting.gameObject;
		waitingText = waiting;

		resultPanel.SetActive(false);

		bigText = PixelUI.PixelText(screen, "3", 22f, PixelUI.Text, PixelUI.Cyan);
		PixelUI.Place(bigText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), bigText.rectTransform.sizeDelta);
		bigText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		DrawBelowGameMenu(bigText.gameObject);
		bigText.gameObject.SetActive(false);

		streakText = PixelUI.PixelText(screen, "DOUBLE KILL", 7f, PixelUI.Yellow, PixelUI.Red);
		PixelUI.Place(streakText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -170f), streakText.rectTransform.sizeDelta);
		streakText.rectTransform.pivot = new Vector2(0.5f, 1f);
		DrawBelowGameMenu(streakText.gameObject);
		streakText.gameObject.SetActive(false);

		tipText = PixelUI.Label(screen, string.Empty, 32f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(tipText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(1100f, 50f));
		tipText.outlineWidth = 0.25f;
		tipText.outlineColor = new Color32(0x0a, 0x0d, 0x17, 255);
		tipText.gameObject.SetActive(false);

		toastText = CreateText("Toast", screen, 40, TextAlignmentOptions.Center);
		SetRect(toastText.rectTransform, new Vector2(0f, -150f), new Vector2(900f, 70f), 0.5f, 1f);
		toastText.color = PixelUI.Yellow;
		toastText.raycastTarget = false;
		toastText.gameObject.SetActive(false);

		// Built last so it draws above everything else.
		RectTransform lost = PixelUI.NewRect(canvas, "ConnectionLostPanel");
		PixelUI.Stretch(lost);
		PixelUI.Fill(lost, "Dim", new Color(0f, 0f, 0f, 0.85f));
		connectionLostPanel = lost.gameObject;

		RectTransform lostWindow = PixelUI.Window(lost, "LostWindow", "HOST LEFT", new Vector2(1100f, 600f), PixelUI.Red);
		connectionLostMessage = PixelUI.Label(lostWindow, string.Empty, 40f, PixelUI.Text, TextAlignmentOptions.Center);
		PixelUI.Place(connectionLostMessage.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(980f, 140f));
		connectionLostCountdown = PixelUI.Label(lostWindow, string.Empty, 30f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(connectionLostCountdown.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -50f), new Vector2(980f, 44f));

		PixelButton back = PixelUI.Button(lostWindow, "BACK TO LOBBY", new Vector2(520f, 100f), PixelUI.Blue, OnBackClicked, 5f);
		PixelUI.Place(back.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(520f, 100f));

		connectionLostPanel.SetActive(false);
	}

	private static TextMeshProUGUI CreateText(string name, Transform parent, float size, TextAlignmentOptions alignment) {
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
		if (PixelUI.BodyFont != null) {
			text.font = PixelUI.BodyFont;
			size *= 1.2f;
		}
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
