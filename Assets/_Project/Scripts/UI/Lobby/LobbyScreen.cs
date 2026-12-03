using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The lobby, rebuilt in the shared pixel style. It replaces the old lobby canvas (which is hidden) and talks to
// LobbyManager directly. Left: the player's loadout (ship, map, power-up guide). Right: the lobby browser, or the
// room once the player is in a lobby. LAN play (direct IP on the same network) starts from here too.
// Added to LobbyScene automatically together with the title screen.
public class LobbyScreen : MonoBehaviour {
	private const int SortingOrder = 50;
	private const float StatusSeconds = 6f;
	private const float LaunchTimeoutSeconds = 25f;

	// ---- Install ----------------------------------------------------------------------------------------------

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
		TryCreate(SceneManager.GetActiveScene());
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		TryCreate(scene);
	}

	private static void TryCreate(Scene scene) {
		if (scene.name != SceneName.LobbyScene.ToString()) return;
		if (FindFirstObjectByType<LobbyScreen>() != null) return;

		new GameObject("LobbyScreen").AddComponent<LobbyScreen>();
		MainMenu.ShowOnFirstVisit();
	}

	private static LobbyScreen instance;

	// ---- State ------------------------------------------------------------------------------------------------

	private TMP_InputField nameInput;
	private Image shipPreview;
	private Image mapPreview;
	private Image mapName;
	private float mapNameRoom = 260f;
	private TextMeshProUGUI mapNote;
	private PixelButton mapButton;

	private Image rightTitle;
	private GameObject browseView;
	private GameObject roomView;
	private RectTransform lobbyRows;
	private TextMeshProUGUI emptyText;

	// Online play needs Unity Services. If they are not up after OnlineWaitSeconds (or failed), the list says so,
	// greys out the online buttons and offers what still works: LAN PLAY, PRACTICE, and RETRY.
	private const float OnlineWaitSeconds = 10f;
	private float onlineWaitStartedAt;
	private GameObject offlineActions;
	private PixelButton[] onlineButtons;
	private bool offlineShown;
	private TMP_InputField codeInput;

	private TextMeshProUGUI roomName;
	private Image roomCode;
	private TextMeshProUGUI roomMap;
	private TextMeshProUGUI roomCount;
	private RectTransform playerRows;
	private PixelButton startButton;
	private PixelButton settingsButton;
	private MatchSettingsPanel.Values roomValues;
	private TextMeshProUGUI lanSummary;
	private TextMeshProUGUI waitingText;

	private TextMeshProUGUI statusText;
	private float statusHideAt;

	private GameObject createDialog;
	private TMP_InputField createName;
	private Image createPlayersValue;
	private PixelButton createVisibility;
	private int createMaxPlayers = 4;
	private bool createPrivate;

	private GameObject launchOverlay;
	private Image launchText;
	private TextMeshProUGUI launchTip;

	// One of these shows under LAUNCHING / CONNECTING while the match loads.
	private static readonly (string en, string vi)[] LoadingTips = {
		("Shoot behind you to fly forward. Every shot is also your engine.", "Bắn ra sau để bay tới. Mỗi phát bắn cũng là động cơ của bạn."),
		("Shoot at a wall just before you hit it to brake.", "Bắn vào tường ngay trước khi đâm để hãm lại."),
		("The pips over FIRE show your bullets. Wait for them to refill before a big fight.", "Các chấm trên nút BẮN là số đạn còn lại. Chờ nạp đầy rồi hẵng lao vào giao chiến."),
		("Drag DASH to aim, let go to dash. Ram an enemy to hurt it, then hit Shockwave up close.", "Kéo nút LƯỚT để ngắm, thả tay để lướt. Lướt trúng đối thủ sẽ gây sát thương; áp sát rồi tung Sóng xung kích."),
		("A hit while dashing stops the dash, so dash when the enemy has just fired.", "Bị trúng khi đang lướt sẽ mất cú lướt, nên hãy lướt ngay sau khi địch vừa bắn."),
		("Missiles turn slowly. Turn hard or get behind them.", "Tên lửa rẽ chậm. Hãy bẻ lái gắt hoặc vòng ra sau nó."),
		("A shield blocks one hit of anything, even a laser.", "Khiên chặn được một đòn bất kỳ, kể cả laser."),
		("The pips under a name show that pilot's health.", "Các chấm dưới tên cho biết máu của phi công đó."),
		("Red arrows at the screen edge point to the nearest enemy.", "Mũi tên đỏ ở mép màn hình chỉ về kẻ địch gần nhất."),
		("In Classic, a destroyed ship ejects its pilot. Finish the pilot to score!", "Ở chế độ Cổ điển, tàu bị phá thì phi công văng ra. Hạ phi công mới được điểm!"),
		("Left-handed? Swap the controls in Settings > HAND.", "Thuận tay trái? Đổi bên các nút trong Cài đặt > TAY."),
	};
	private float launchStartedAt;

	private GameObject lanDialog;
	private TMP_InputField lanIp;
	private RectTransform lanRoomRows;
	private TextMeshProUGUI lanRoomsEmpty;
	private int lanShownVersion = -1;
	private bool lanScanning;
	private TextMeshProUGUI lanStatus;

	private List<Lobby> lastLobbies = new List<Lobby>();

	// Lobby list filter: null shows every lobby, otherwise only lobbies playing that mode.
	private MatchMode? modeFilter;
	private PixelButton[] filterButtons;
	private Lobby currentLobby;
	private readonly Dictionary<string, Sprite> mapPreviews = new Dictionary<string, Sprite>();

	// ---- Lifecycle --------------------------------------------------------------------------------------------

	private void Awake() {
		instance = this;
		HideOldLobbyUi();
		Build();
		ShowBrowse();
		// Back: close a dialog, otherwise return to the title screen (leaving the room, like BACK).
		BackButton.Register(this, SortingOrder + 10, () => createDialog.activeSelf || lanDialog.activeSelf, () => {
			createDialog.SetActive(false);
			lanDialog.SetActive(false);
		});
		BackButton.Register(this, SortingOrder, () => !MainMenu.IsOpen && !launchOverlay.activeSelf, Back);
		onlineWaitStartedAt = Time.unscaledTime;
	}

	private bool OnlineUnavailable => !LobbyManager.ServicesReady
		&& (NetworkBootstrap.State == NetworkBootstrap.OnlineState.Failed || Time.unscaledTime - onlineWaitStartedAt > OnlineWaitSeconds);

	private void RefreshOnlineState() {
		bool offline = OnlineUnavailable;
		if (browseView.activeSelf && lastLobbies.Count == 0) {
			emptyText.text = Loc.T(offline ? "Online play is not available right now. LAN PLAY and PRACTICE still work."
				: LobbyManager.ServicesReady ? "No open lobbies yet. Create one!" : "Connecting to online services...");
		}
		offlineActions.SetActive(offline && browseView.activeSelf);
		if (offline == offlineShown) return;
		offlineShown = offline;
		foreach (PixelButton button in onlineButtons) button.SetInteractable(!offline);
	}

	private void RetryOnline() {
		onlineWaitStartedAt = Time.unscaledTime;
		NetworkBootstrap.Retry();
		ShowStatus("Connecting to online services...");
	}

	private void Start() {
		if (LobbyManager.Instance != null) {
			LobbyManager.Instance.OnJoinedLobby += HandleJoinedLobby;
			LobbyManager.Instance.OnJoinedLobbyUpdate += HandleJoinedLobby;
			LobbyManager.Instance.OnLeftLobby += HandleLeftLobby;
			LobbyManager.Instance.OnKickedFromLobby += HandleKicked;
			LobbyManager.Instance.OnLobbyListChanged += HandleLobbyList;
			LobbyManager.Instance.OnGameStarted += HandleGameStarted;
			LobbyManager.Instance.OnLobbyMessage += ShowStatus;
			LobbyManager.Instance.OnStartFailed += HandleStartFailed;

			// Back from a match while still in a lobby: show the room straight away.
			Lobby joined = LobbyManager.Instance.GetJoinedLobby();
			if (joined != null) ShowRoom(joined);
		}
		if (PlayerProfile.Instance != null) {
			PlayerProfile.Instance.OnPlayerNameChanged += HandleNameChanged;
			nameInput.SetTextWithoutNotify(PlayerProfile.Instance.PlayerName);
		}
		ShipSkinMenu.SelectionChanged += RefreshLoadout;
		RefreshLoadout();
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
		if (LobbyManager.Instance != null) {
			LobbyManager.Instance.OnJoinedLobby -= HandleJoinedLobby;
			LobbyManager.Instance.OnJoinedLobbyUpdate -= HandleJoinedLobby;
			LobbyManager.Instance.OnLeftLobby -= HandleLeftLobby;
			LobbyManager.Instance.OnKickedFromLobby -= HandleKicked;
			LobbyManager.Instance.OnLobbyListChanged -= HandleLobbyList;
			LobbyManager.Instance.OnGameStarted -= HandleGameStarted;
			LobbyManager.Instance.OnLobbyMessage -= ShowStatus;
			LobbyManager.Instance.OnStartFailed -= HandleStartFailed;
			LobbyManager.Instance.AutoRefreshLobbyList = false;
		}
		if (PlayerProfile.Instance != null) PlayerProfile.Instance.OnPlayerNameChanged -= HandleNameChanged;
		ShipSkinMenu.SelectionChanged -= RefreshLoadout;
	}

	private void Update() {
		// Only poll the lobby list while the browser is actually visible.
		if (LobbyManager.Instance != null) {
			LobbyManager.Instance.AutoRefreshLobbyList = browseView.activeSelf && !MainMenu.IsOpen && currentLobby == null;
		}

		if (statusText.gameObject.activeSelf && Time.unscaledTime >= statusHideAt) statusText.gameObject.SetActive(false);
		UpdateLanFinder();

		RefreshOnlineState();

		if (launchOverlay.activeSelf && Time.unscaledTime - launchStartedAt > LaunchTimeoutSeconds) {
			launchOverlay.SetActive(false);
			ShowStatus("The game did not start. Check your connection and try again.");
		}
	}

	// The scene still holds the old lobby canvas; hide it so only this screen is visible.
	private static void HideOldLobbyUi() {
		HideCanvasOf(FindObjectsByType<LobbyListUI>(FindObjectsInactive.Include, FindObjectsSortMode.None));
		HideCanvasOf(FindObjectsByType<LobbyUI>(FindObjectsInactive.Include, FindObjectsSortMode.None));
		HideCanvasOf(FindObjectsByType<LobbyCreateUI>(FindObjectsInactive.Include, FindObjectsSortMode.None));
		HideCanvasOf(FindObjectsByType<PlayerNametagUI>(FindObjectsInactive.Include, FindObjectsSortMode.None));
	}

	private static void HideCanvasOf(Component[] components) {
		foreach (Component component in components) {
			Canvas canvas = component.GetComponentInParent<Canvas>(true);
			GameObject target = canvas != null ? canvas.rootCanvas.gameObject : component.gameObject;
			target.SetActive(false);
		}
	}

	// ---- Build ------------------------------------------------------------------------------------------------

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "LobbyCanvas", SortingOrder);
		Transform canvas = screen.parent;
		PixelUI.Starfield(canvas, 3, 3f, new Vector2(0.003f, 0.001f), true).transform.SetAsFirstSibling();

		BuildTopBar(screen);
		BuildLoadout(screen);
		BuildRightPanel(screen);
		BuildCreateDialog(canvas);
		BuildLanDialog(canvas);
		BuildLaunchOverlay(canvas);
	}

	private void BuildTopBar(RectTransform screen) {
		Image title = PixelUI.PixelText(screen, "LOBBY", 8f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -26f), title.rectTransform.sizeDelta);

		Image pilot = PixelUI.PixelText(screen, "PILOT", 4f, PixelUI.Muted);
		PixelUI.Place(pilot.rectTransform, new Vector2(0f, 1f), new Vector2(370f, -48f), pilot.rectTransform.sizeDelta);

		// The name field starts after the label, which is wider in Vietnamese ("PHI CÔNG") than in English ("PILOT").
		float nameX = Mathf.Max(510f, 370f + pilot.rectTransform.sizeDelta.x + 24f);
		nameInput = PixelUI.InputField(screen, new Vector2(460f, 80f), "Your name", string.Empty, PlayerProfile.MaxNameLength);
		PixelUI.Place((RectTransform)nameInput.transform, new Vector2(0f, 1f), new Vector2(nameX, -26f), new Vector2(460f, 80f));
		nameInput.onEndEdit.AddListener(CommitName);

		PixelButton back = PixelUI.Button(screen, "BACK", new Vector2(220f, 80f), PixelUI.Red, Back);
		PixelUI.Place(back.Rect, new Vector2(1f, 1f), new Vector2(-40f, -26f), new Vector2(220f, 80f));

		PixelButton settings = PixelUI.Button(screen, "SETTINGS", new Vector2(320f, 80f), PixelUI.PanelLight, SettingsPanel.Show);
		PixelUI.Place(settings.Rect, new Vector2(1f, 1f), new Vector2(-280f, -26f), new Vector2(320f, 80f));
	}

	private void BuildLoadout(RectTransform screen) {
		RectTransform panel = PixelUI.Window(screen, "Loadout", "LOADOUT", new Vector2(560f, 900f), PixelUI.Cyan);
		PixelUI.Place(panel, new Vector2(0f, 0f), new Vector2(40f, 30f), new Vector2(560f, 900f));

		// Ship card
		Image shipCard = PixelUI.Frame(panel, "ShipCard", PixelUI.PanelLight, PixelUI.Border);
		PixelUI.Place(shipCard.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(500f, 250f));
		Image shipPad = PixelUI.Frame(shipCard.rectTransform, "ShipPad", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(shipPad.rectTransform, new Vector2(0f, 0.5f), new Vector2(24f, 0f), new Vector2(200f, 200f));
		shipPreview = PixelUI.NewRect(shipPad.rectTransform, "Ship").gameObject.AddComponent<Image>();
		shipPreview.preserveAspect = true;
		shipPreview.raycastTarget = false;
		PixelUI.Stretch(shipPreview.rectTransform, 24f);
		Image shipLabel = PixelUI.PixelText(shipCard.rectTransform, "SHIP", 5f, PixelUI.Text);
		PixelUI.Place(shipLabel.rectTransform, new Vector2(0f, 1f), new Vector2(250f, -40f), shipLabel.rectTransform.sizeDelta);
		PixelButton changeShip = PixelUI.Button(shipCard.rectTransform, "CHANGE", new Vector2(220f, 80f), PixelUI.Blue, ShipSkinMenu.Show);
		PixelUI.Place(changeShip.Rect, new Vector2(0f, 0f), new Vector2(250f, 30f), new Vector2(220f, 80f));

		// Map card
		Image mapCard = PixelUI.Frame(panel, "MapCard", PixelUI.PanelLight, PixelUI.Border);
		PixelUI.Place(mapCard.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -395f), new Vector2(500f, 330f));
		Image mapLabel = PixelUI.PixelText(mapCard.rectTransform, "MAP", 5f, PixelUI.Text);
		PixelUI.Place(mapLabel.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -24f), mapLabel.rectTransform.sizeDelta);
		// The map name is right-aligned on the same line; it gets what the label leaves ("BẢN ĐỒ" is long).
		mapNameRoom = 500f - 24f - 24f - mapLabel.rectTransform.sizeDelta.x - 16f;
		mapName = PixelUI.PixelText(mapCard.rectTransform, "OPEN ARENA", 4f, PixelUI.Orange);
		PixelUI.Place(mapName.rectTransform, new Vector2(1f, 1f), new Vector2(-24f, -30f), mapName.rectTransform.sizeDelta);
		Image mapPad = PixelUI.Frame(mapCard.rectTransform, "MapPad", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(mapPad.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(452f, 250f - 18f));
		mapPreview = PixelUI.NewRect(mapPad.rectTransform, "Preview").gameObject.AddComponent<Image>();
		mapPreview.preserveAspect = true;
		mapPreview.raycastTarget = false;
		PixelUI.Stretch(mapPreview.rectTransform, 14f);
		mapPreview.rectTransform.offsetMax = new Vector2(-14f, -14f);
		mapPreview.rectTransform.offsetMin = new Vector2(14f, 60f);
		mapButton = PixelUI.Button(mapPad.rectTransform, "CHANGE", new Vector2(220f, 64f), PixelUI.Orange, OpenMapMenu, 4f);
		PixelUI.Place(mapButton.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(220f, 64f));
		// Shown in place of the CHANGE button when only the host may change the map.
		mapNote = PixelUI.Label(mapPad.rectTransform, string.Empty, 24f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(mapNote.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(420f, 40f));

		// Power-up guide
		PixelButton powerUps = PixelUI.Button(panel, "POWER-UPS", new Vector2(500f, 96f), PixelUI.Purple, PowerUpGuideMenu.Show, 5f);
		PixelUI.Place(powerUps.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(500f, 96f));
	}

	private void BuildRightPanel(RectTransform screen) {
		Image panelFrame = PixelUI.Frame(screen, "LobbyPanel", PixelUI.Panel, PixelUI.Border);
		RectTransform panel = panelFrame.rectTransform;
		panel.anchorMin = new Vector2(0f, 0f);
		panel.anchorMax = new Vector2(1f, 1f);
		panel.offsetMin = new Vector2(640f, 30f);
		panel.offsetMax = new Vector2(-40f, -150f);

		Image bar = PixelUI.Frame(panel, "TitleBar", PixelUI.PanelLight, PixelUI.Yellow);
		bar.rectTransform.anchorMin = new Vector2(0f, 1f);
		bar.rectTransform.anchorMax = new Vector2(1f, 1f);
		bar.rectTransform.pivot = new Vector2(0.5f, 1f);
		bar.rectTransform.offsetMin = new Vector2(16f, -100f);
		bar.rectTransform.offsetMax = new Vector2(-16f, -16f);
		rightTitle = PixelUI.PixelText(bar.rectTransform, "LOBBY LIST", 6f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(rightTitle.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, rightTitle.rectTransform.sizeDelta);

		browseView = BuildBrowseView(panel);
		roomView = BuildRoomView(panel);

		statusText = PixelUI.Label(panel, string.Empty, 26f, PixelUI.Yellow, TextAlignmentOptions.Center);
		statusText.rectTransform.anchorMin = new Vector2(0f, 0f);
		statusText.rectTransform.anchorMax = new Vector2(1f, 0f);
		statusText.rectTransform.pivot = new Vector2(0.5f, 0f);
		statusText.rectTransform.offsetMin = new Vector2(30f, 140f);
		statusText.rectTransform.offsetMax = new Vector2(-30f, 180f);
		statusText.gameObject.SetActive(false);
	}

	private GameObject BuildBrowseView(RectTransform panel) {
		RectTransform view = PixelUI.NewRect(panel, "Browse");
		PixelUI.Stretch(view);
		view.offsetMax = new Vector2(0f, -110f);

		// Toolbar: create / refresh on the left, join by code on the right.
		PixelButton create = PixelUI.Button(view, "CREATE", new Vector2(250f, 84f), PixelUI.Green, OpenCreateDialog);
		PixelUI.Place(create.Rect, new Vector2(0f, 1f), new Vector2(30f, -10f), new Vector2(250f, 84f));
		PixelButton refresh = PixelUI.Button(view, "REFRESH", new Vector2(270f, 84f), PixelUI.Blue, () => LobbyManager.Instance?.RefreshLobbyList());
		PixelUI.Place(refresh.Rect, new Vector2(0f, 1f), new Vector2(300f, -10f), new Vector2(270f, 84f));

		PixelButton joinCode = PixelUI.Button(view, "JOIN", new Vector2(180f, 84f), PixelUI.Orange, JoinByCode);
		PixelUI.Place(joinCode.Rect, new Vector2(1f, 1f), new Vector2(-30f, -10f), new Vector2(180f, 84f));
		codeInput = PixelUI.InputField(view, new Vector2(280f, 84f), "Lobby code", string.Empty, 12);
		PixelUI.Place((RectTransform)codeInput.transform, new Vector2(1f, 1f), new Vector2(-230f, -10f), new Vector2(280f, 84f));

		// Filter: every lobby, or only one mode.
		Image show = PixelUI.PixelText(view, "SHOW", 3f, PixelUI.Muted);
		PixelUI.Place(show.rectTransform, new Vector2(0f, 1f), new Vector2(34f, -126f), show.rectTransform.sizeDelta);
		string[] filterLabels = { "ALL", "QUICK MATCH", "CLASSIC" };
		MatchMode?[] filterModes = { null, MatchMode.QuickMatch, MatchMode.Classic };
		float[] filterWidths = { 140f, 260f, 200f };
		filterButtons = new PixelButton[filterLabels.Length];
		float filterX = 120f;
		for (int i = 0; i < filterLabels.Length; i++) {
			MatchMode? filter = filterModes[i];
			PixelButton button = PixelUI.Button(view, filterLabels[i], new Vector2(filterWidths[i], 56f), PixelUI.PanelLight, () => SetModeFilter(filter), 3f);
			PixelUI.Place(button.Rect, new Vector2(0f, 1f), new Vector2(filterX, -110f), new Vector2(filterWidths[i], 56f));
			filterButtons[i] = button;
			filterX += filterWidths[i] + 14f;
		}
		RefreshFilterButtons();

		// Column headers, at the same fractions of the width as the row columns below.
		AddHeader(view, "NAME", NameColumn.x);
		AddHeader(view, "MODE", ModeColumn.x);
		AddHeader(view, "MAP", MapColumn.x);
		AddHeader(view, "PLAYERS", PlayersColumn.x);

		RectTransform list = PixelUI.ScrollList(view, Vector2.zero, 12f).parent.parent as RectTransform;
		list.anchorMin = new Vector2(0f, 0f);
		list.anchorMax = new Vector2(1f, 1f);
		list.offsetMin = new Vector2(30f, 200f);
		list.offsetMax = new Vector2(-30f, -230f);
		lobbyRows = (RectTransform)list.GetChild(0).GetChild(0);

		// Bottom row: the fastest way into an online match, and LAN play.
		PixelButton quick = PixelUI.Button(view, "QUICK JOIN", new Vector2(540f, 90f), PixelUI.Green, QuickJoin, 5f);
		PixelUI.Place(quick.Rect, new Vector2(0.5f, 0f), new Vector2(-290f, 30f), new Vector2(540f, 90f));
		quick.Rect.pivot = new Vector2(0.5f, 0f);
		PixelButton lan = PixelUI.Button(view, "LAN PLAY (SAME WI-FI)", new Vector2(540f, 90f), PixelUI.Cyan, OpenLanDialog, 4f);
		PixelUI.Place(lan.Rect, new Vector2(0.5f, 0f), new Vector2(290f, 30f), new Vector2(540f, 90f));
		lan.Rect.pivot = new Vector2(0.5f, 0f);

		emptyText = PixelUI.Label(view, string.Empty, 30f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(emptyText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(1000f, 90f));

		// Offline: what still works, right under the message.
		RectTransform actions = PixelUI.NewRect(view, "OfflineActions");
		PixelUI.Place(actions, new Vector2(0.5f, 0.5f), new Vector2(0f, -50f), new Vector2(640f, 84f));
		actions.pivot = new Vector2(0.5f, 0.5f);
		PixelButton practice = PixelUI.Button(actions, "PRACTICE", new Vector2(300f, 84f), PixelUI.Orange, () => OpenPracticeSetup(), 5f);
		PixelUI.Place(practice.Rect, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(300f, 84f));
		practice.Rect.pivot = new Vector2(0f, 0.5f);
		PixelButton retry = PixelUI.Button(actions, "RETRY", new Vector2(300f, 84f), PixelUI.Blue, RetryOnline, 5f);
		PixelUI.Place(retry.Rect, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(300f, 84f));
		retry.Rect.pivot = new Vector2(1f, 0.5f);
		offlineActions = actions.gameObject;
		offlineActions.SetActive(false);

		onlineButtons = new[] { create, refresh, joinCode, quick };
		return view.gameObject;
	}

	// Lobby row columns as (start, end) fractions of the row width; the JOIN button sits at the right edge.
	private static readonly Vector2 NameColumn = new Vector2(0.03f, 0.33f);
	private static readonly Vector2 ModeColumn = new Vector2(0.35f, 0.53f);
	private static readonly Vector2 MapColumn = new Vector2(0.55f, 0.71f);
	private static readonly Vector2 PlayersColumn = new Vector2(0.73f, 0.84f);

	private static void AddHeader(RectTransform parent, string text, float start) {
		Image header = PixelUI.PixelText(parent, text, 3f, PixelUI.Muted);
		RectTransform rect = header.rectTransform;
		rect.anchorMin = rect.anchorMax = new Vector2(start, 1f);
		rect.pivot = new Vector2(0f, 1f);
		rect.anchoredPosition = new Vector2(30f, -186f);
	}

	private static void PlaceInColumn(RectTransform rect, Vector2 column) {
		rect.anchorMin = new Vector2(column.x, 0f);
		rect.anchorMax = new Vector2(column.y, 1f);
		rect.pivot = new Vector2(0f, 0.5f);
		rect.offsetMin = rect.offsetMax = Vector2.zero;
	}

	private GameObject BuildRoomView(RectTransform panel) {
		RectTransform view = PixelUI.NewRect(panel, "Room");
		PixelUI.Stretch(view);
		view.offsetMax = new Vector2(0f, -110f);

		roomName = PixelUI.Label(view, string.Empty, 44f, PixelUI.Text, TextAlignmentOptions.TopLeft);
		roomName.fontStyle = FontStyles.Bold;
		PixelUI.Place(roomName.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -14f), new Vector2(760f, 60f));

		roomCode = PixelUI.PixelText(view, "CODE", 5f, PixelUI.Yellow);
		PixelUI.Place(roomCode.rectTransform, new Vector2(1f, 1f), new Vector2(-40f, -20f), roomCode.rectTransform.sizeDelta);

		roomMap = PixelUI.Label(view, string.Empty, 30f, PixelUI.Orange, TextAlignmentOptions.TopLeft);
		PixelUI.Place(roomMap.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -84f), new Vector2(560f, 44f));
		// The match settings in one line, for everyone; the host changes them in MATCH SETTINGS.
		roomCount = PixelUI.Label(view, string.Empty, 30f, PixelUI.Cyan, TextAlignmentOptions.TopRight);
		PixelUI.Place(roomCount.rectTransform, new Vector2(1f, 1f), new Vector2(-40f, -84f), new Vector2(580f, 44f));

		RectTransform list = PixelUI.ScrollList(view, Vector2.zero, 12f).parent.parent as RectTransform;
		list.anchorMin = new Vector2(0f, 0f);
		list.anchorMax = new Vector2(1f, 1f);
		list.offsetMin = new Vector2(30f, 200f);
		list.offsetMax = new Vector2(-30f, -150f);
		playerRows = (RectTransform)list.GetChild(0).GetChild(0);

		PixelButton leave = PixelUI.Button(view, "LEAVE", new Vector2(260f, 96f), PixelUI.Red, () => LobbyManager.Instance?.LeaveLobby(), 5f);
		PixelUI.Place(leave.Rect, new Vector2(0f, 0f), new Vector2(30f, 30f), new Vector2(260f, 96f));

		settingsButton = PixelUI.Button(view, "MATCH SETTINGS", new Vector2(440f, 96f), PixelUI.Purple, OpenRoomSettings, 4f);
		PixelUI.Place(settingsButton.Rect, new Vector2(0f, 0f), new Vector2(310f, 30f), new Vector2(440f, 96f));

		startButton = PixelUI.Button(view, "START", new Vector2(300f, 96f), PixelUI.Green, StartGame, 6f);
		PixelUI.Place(startButton.Rect, new Vector2(1f, 0f), new Vector2(-30f, 30f), new Vector2(300f, 96f));

		waitingText = PixelUI.Label(view, "Waiting for the host to start...", 30f, PixelUI.Muted, TextAlignmentOptions.Right);
		PixelUI.Place(waitingText.rectTransform, new Vector2(1f, 0f), new Vector2(-40f, 56f), new Vector2(700f, 44f));
		return view.gameObject;
	}

	private void BuildCreateDialog(Transform canvas) {
		RectTransform dialog = PixelUI.NewRect(canvas, "CreateDialog");
		PixelUI.Stretch(dialog);
		PixelUI.Fill(dialog, "Dim", PixelUI.Dim).raycastTarget = true;
		createDialog = dialog.gameObject;

		RectTransform window = PixelUI.Window(dialog, "CreateWindow", "CREATE LOBBY", new Vector2(960f, 640f), PixelUI.Green);

		Image nameLabel = PixelUI.PixelText(window, "NAME", 4f, PixelUI.Text);
		PixelUI.Place(nameLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -150f), nameLabel.rectTransform.sizeDelta);
		createName = PixelUI.InputField(window, new Vector2(600f, 80f), "Lobby name", string.Empty, 30);
		PixelUI.Place((RectTransform)createName.transform, new Vector2(1f, 1f), new Vector2(-60f, -130f), new Vector2(600f, 80f));

		Image playersLabel = PixelUI.PixelText(window, "PLAYERS", 4f, PixelUI.Text);
		PixelUI.Place(playersLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -270f), playersLabel.rectTransform.sizeDelta);
		PixelButton minus = PixelUI.Button(window, "-", new Vector2(90f, 80f), PixelUI.PanelLight, () => ChangeMaxPlayers(-1), 6f);
		PixelUI.Place(minus.Rect, new Vector2(1f, 1f), new Vector2(-480f, -250f), new Vector2(90f, 80f));
		createPlayersValue = PixelUI.PixelText(window, "4", 6f, PixelUI.Yellow);
		PixelUI.Place(createPlayersValue.rectTransform, new Vector2(1f, 1f), new Vector2(-330f, -260f), createPlayersValue.rectTransform.sizeDelta);
		createPlayersValue.rectTransform.pivot = new Vector2(0.5f, 1f);
		PixelButton plus = PixelUI.Button(window, "+", new Vector2(90f, 80f), PixelUI.PanelLight, () => ChangeMaxPlayers(1), 6f);
		PixelUI.Place(plus.Rect, new Vector2(1f, 1f), new Vector2(-150f, -250f), new Vector2(90f, 80f));

		Image visibilityLabel = PixelUI.PixelText(window, "TYPE", 4f, PixelUI.Text);
		PixelUI.Place(visibilityLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -390f), visibilityLabel.rectTransform.sizeDelta);
		createVisibility = PixelUI.Button(window, "PUBLIC", new Vector2(330f, 80f), PixelUI.Blue, ToggleVisibility, 4f);
		PixelUI.Place(createVisibility.Rect, new Vector2(1f, 1f), new Vector2(-150f, -370f), new Vector2(330f, 80f));

		PixelButton cancel = PixelUI.Button(window, "CANCEL", new Vector2(280f, 90f), PixelUI.PanelLight, () => createDialog.SetActive(false), 5f);
		PixelUI.Place(cancel.Rect, new Vector2(0.5f, 0f), new Vector2(-170f, 40f), new Vector2(280f, 90f));
		PixelButton confirm = PixelUI.Button(window, "CREATE", new Vector2(280f, 90f), PixelUI.Green, CreateLobby, 5f);
		PixelUI.Place(confirm.Rect, new Vector2(0.5f, 0f), new Vector2(170f, 40f), new Vector2(280f, 90f));

		createDialog.SetActive(false);
	}

	private void BuildLaunchOverlay(Transform canvas) {
		RectTransform overlay = PixelUI.NewRect(canvas, "LaunchOverlay");
		PixelUI.Stretch(overlay);
		PixelUI.Fill(overlay, "Dim", new Color(0f, 0f, 0f, 0.85f)).raycastTarget = true;
		launchText = PixelUI.PixelText(overlay, "LAUNCHING...", 9f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(launchText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, launchText.rectTransform.sizeDelta);

		Image tipLabel = PixelUI.PixelText(overlay, "TIP", 4f, PixelUI.Cyan);
		PixelUI.Place(tipLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 210f), tipLabel.rectTransform.sizeDelta);
		tipLabel.rectTransform.pivot = new Vector2(0.5f, 0f);
		launchTip = PixelUI.Label(overlay, string.Empty, 34f, PixelUI.Text, TextAlignmentOptions.Center);
		PixelUI.Place(launchTip.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(1500f, 110f));
		launchTip.rectTransform.pivot = new Vector2(0.5f, 0f);
		launchOverlay = overlay.gameObject;
		launchOverlay.SetActive(false);
	}

	private void BuildLanDialog(Transform canvas) {
		RectTransform dialog = PixelUI.NewRect(canvas, "LanDialog");
		PixelUI.Stretch(dialog);
		PixelUI.Fill(dialog, "Dim", PixelUI.Dim);
		lanDialog = dialog.gameObject;

		RectTransform window = PixelUI.Window(dialog, "LanWindow", "LAN PLAY", new Vector2(1100f, 960f), PixelUI.Cyan);

		// Rooms hosted on the same Wi-Fi, found automatically (LanDiscovery): tap JOIN, no address to type.
		Image roomsLabel = PixelUI.PixelText(window, "ROOMS ON THIS WI-FI", 4f, PixelUI.Text);
		PixelUI.Place(roomsLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -128f), roomsLabel.rectTransform.sizeDelta);
		Image roomsBox = PixelUI.Frame(window, "LanRooms", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(roomsBox.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(980f, 300f));
		lanRoomRows = roomsBox.rectTransform;
		lanRoomsEmpty = PixelUI.Label(roomsBox.rectTransform, "Looking for rooms... Ask a friend on the same Wi-Fi to press HOST.", 26f, PixelUI.Muted,
			TextAlignmentOptions.Center);
		PixelUI.Stretch(lanRoomsEmpty.rectTransform, 30f);

		// Match options only matter for the host; a player who joins plays in the host's match.
		Image matchLabel = PixelUI.PixelText(window, "MATCH", 4f, PixelUI.Text);
		PixelUI.Place(matchLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -505f), matchLabel.rectTransform.sizeDelta);
		lanSummary = PixelUI.Label(window, string.Empty, 28f, PixelUI.Cyan, TextAlignmentOptions.Left);
		PixelUI.Place(lanSummary.rectTransform, new Vector2(0f, 1f), new Vector2(220f, -497f), new Vector2(560f, 44f));
		PixelButton change = PixelUI.Button(window, "CHANGE", new Vector2(220f, 76f), PixelUI.Purple, OpenLanSettings, 4f);
		PixelUI.Place(change.Rect, new Vector2(1f, 1f), new Vector2(-60f, -487f), new Vector2(220f, 76f));
		RefreshLanSummary();

		PixelButton host = PixelUI.Button(window, "HOST A ROOM", new Vector2(560f, 100f), PixelUI.Green, HostLan, 6f);
		PixelUI.Place(host.Rect, new Vector2(0.5f, 1f), new Vector2(0f, -585f), new Vector2(560f, 100f));
		host.Rect.pivot = new Vector2(0.5f, 1f);

		// Fallback when a network blocks the finder (some guest or school Wi-Fi): join by address.
		Image byIp = PixelUI.PixelText(window, "OR BY ADDRESS", 3f, PixelUI.Muted);
		PixelUI.Place(byIp.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -735f), byIp.rectTransform.sizeDelta);
		lanIp = PixelUI.InputField(window, new Vector2(420f, 70f), "192.168.1.10", string.Empty, 64);
		PixelUI.Place((RectTransform)lanIp.transform, new Vector2(1f, 1f), new Vector2(-260f, -715f), new Vector2(420f, 70f));
		PixelButton join = PixelUI.Button(window, "JOIN", new Vector2(180f, 70f), PixelUI.Blue, JoinLan, 4f);
		PixelUI.Place(join.Rect, new Vector2(1f, 1f), new Vector2(-60f, -715f), new Vector2(180f, 70f));

		lanStatus = PixelUI.Label(window, string.Empty, 26f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(lanStatus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -800f), new Vector2(980f, 40f));

		PixelButton cancel = PixelUI.Button(window, "CANCEL", new Vector2(280f, 84f), PixelUI.PanelLight, () => lanDialog.SetActive(false), 5f);
		PixelUI.Place(cancel.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(280f, 84f));

		lanDialog.SetActive(false);
	}

	// ---- Views ------------------------------------------------------------------------------------------------

	private void ShowBrowse() {
		currentLobby = null;
		browseView.SetActive(true);
		roomView.SetActive(false);
		PixelUI.SetPixelText(rightTitle, "LOBBY LIST", 6f, PixelUI.Yellow, PixelUI.Orange);
		RebuildLobbyRows();
		RefreshLoadout();
	}

	private void ShowRoom(Lobby lobby) {
		currentLobby = lobby;
		browseView.SetActive(false);
		roomView.SetActive(true);
		PixelUI.SetPixelText(rightTitle, "ROOM", 6f, PixelUI.Yellow, PixelUI.Orange);

		bool isHost = lobby.HostId == AuthenticationService.Instance.PlayerId;
		roomName.text = lobby.Name;
		PixelUI.SetPixelText(roomCode, Loc.F("CODE {0}", lobby.LobbyCode), 5f, PixelUI.Yellow, PixelUI.Yellow);
		MapCatalog.MapInfo map = MapCatalog.FindByScene(LobbyManager.GetLobbyMap(lobby)) ?? MapCatalog.Selected;
		int bots = LobbyManager.GetLobbyBots(lobby);
		int seatsUsed = lobby.Players.Count + bots;
		string seats = bots > 0 ? Loc.F("{0} + {1} bots / {2}", lobby.Players.Count, bots, lobby.MaxPlayers) : Loc.F("{0} / {1} players", lobby.Players.Count, lobby.MaxPlayers);
		roomMap.text = Loc.F("Map: {0}   -   {1}", map.displayName, seats);

		roomValues = LobbyValues(lobby);
		roomCount.text = MatchSettingsPanel.Summary(roomValues);
		settingsButton.SetLabel(isHost ? "MATCH SETTINGS" : "VIEW SETTINGS");
		MatchSettingsPanel.UpdateIfOpen(roomValues);

		PixelUI.Clear(playerRows);
		foreach (Player player in lobby.Players) {
			AddPlayerRow(player, lobby, isHost);
		}
		for (int i = 0; i < bots; i++) {
			AddBotRow(i, bots, isHost);
		}

		// A person joined a lobby that bots had filled: drop bots so everyone fits.
		if (isHost && seatsUsed > lobby.MaxPlayers) LobbyManager.Instance?.SetLobbyBots(lobby.MaxPlayers - lobby.Players.Count);

		startButton.gameObject.SetActive(isHost);
		waitingText.gameObject.SetActive(!isHost);
		RefreshLoadout();
	}

	private void AddPlayerRow(Player player, Lobby lobby, bool localIsHost) {
		bool isLocal = player.Id == AuthenticationService.Instance.PlayerId;
		bool isHost = player.Id == lobby.HostId;

		RectTransform row = PixelUI.Row(playerRows, "Player", 96f, isLocal ? Color.Lerp(PixelUI.PanelLight, PixelUI.Cyan, 0.15f) : PixelUI.PanelLight);

		string name = player.Data != null && player.Data.TryGetValue(LobbyManager.KEY_PLAYER_NAME, out PlayerDataObject data) ? data.Value : "Pilot";
		TextMeshProUGUI label = PixelUI.Label(row, isLocal ? Loc.F("{0}  (you)", name) : name, 34f, PixelUI.Text, TextAlignmentOptions.Left);
		label.rectTransform.anchorMin = new Vector2(0f, 0f);
		label.rectTransform.anchorMax = new Vector2(1f, 1f);
		label.rectTransform.offsetMin = new Vector2(30f, 0f);
		label.rectTransform.offsetMax = new Vector2(-360f, 0f);

		if (isHost) {
			Image badge = PixelUI.PixelText(row, "HOST", 4f, PixelUI.Yellow, PixelUI.Orange);
			PixelUI.Place(badge.rectTransform, new Vector2(1f, 0.5f), new Vector2(-220f, 0f), badge.rectTransform.sizeDelta);
			badge.rectTransform.pivot = new Vector2(1f, 0.5f);
		}

		if (localIsHost && !isLocal) {
			PixelButton kick = PixelUI.Button(row, "KICK", new Vector2(160f, 64f), PixelUI.Red, () => LobbyManager.Instance?.KickPlayer(player), 4f);
			PixelUI.Place(kick.Rect, new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(160f, 64f));
			kick.Rect.pivot = new Vector2(1f, 0.5f);
		}
	}

	private void AddBotRow(int index, int botCount, bool localIsHost) {
		RectTransform row = PixelUI.Row(playerRows, "Bot", 96f, Color.Lerp(PixelUI.PanelLight, PixelUI.Purple, 0.15f));

		TextMeshProUGUI label = PixelUI.Label(row, Bots.DisplayName(Bots.IdFor(index)), 34f, PixelUI.Text, TextAlignmentOptions.Left);
		label.rectTransform.anchorMin = new Vector2(0f, 0f);
		label.rectTransform.anchorMax = new Vector2(1f, 1f);
		label.rectTransform.offsetMin = new Vector2(30f, 0f);
		label.rectTransform.offsetMax = new Vector2(-360f, 0f);

		Image badge = PixelUI.PixelText(row, "AI", 4f, PixelUI.Cyan);
		PixelUI.Place(badge.rectTransform, new Vector2(1f, 0.5f), new Vector2(-220f, 0f), badge.rectTransform.sizeDelta);
		badge.rectTransform.pivot = new Vector2(1f, 0.5f);

		// Bots are interchangeable, so REMOVE simply takes one away.
		if (localIsHost) {
			PixelButton remove = PixelUI.Button(row, "REMOVE", new Vector2(190f, 64f), PixelUI.Red,
				() => LobbyManager.Instance?.SetLobbyBots(botCount - 1), 4f);
			PixelUI.Place(remove.Rect, new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(190f, 64f));
			remove.Rect.pivot = new Vector2(1f, 0.5f);
		}
	}

	private static MatchSettingsPanel.Values LobbyValues(Lobby lobby) {
		return new MatchSettingsPanel.Values {
			mode = LobbyManager.GetLobbyMode(lobby),
			seconds = LobbyManager.GetLobbyQuickMatchSeconds(lobby),
			bots = LobbyManager.GetLobbyBots(lobby),
			level = LobbyManager.GetLobbyBotLevel(lobby),
			// Bots fill free seats only.
			maxBots = Mathf.Clamp(lobby.MaxPlayers - lobby.Players.Count, 0, Bots.MaxBots)
		};
	}

	// Everyone can open it; only the host can change anything, and each change is sent to the lobby.
	private void OpenRoomSettings() {
		if (currentLobby == null) return;
		bool isHost = currentLobby.HostId == AuthenticationService.Instance.PlayerId;
		MatchSettingsPanel.Values shown = LobbyValues(currentLobby);
		MatchSettingsPanel.Show(shown, isHost, changed => {
			LobbyManager manager = LobbyManager.Instance;
			if (manager == null) return;
			if (changed.mode != shown.mode) manager.SetLobbyMode(changed.mode);
			if (changed.seconds != shown.seconds) manager.SetLobbyQuickMatchSeconds(changed.seconds);
			if (changed.bots != shown.bots) manager.SetLobbyBots(changed.bots);
			if (changed.level != shown.level) manager.SetLobbyBotLevel(changed.level);
			shown = changed;
		});
	}

	private void RebuildLobbyRows() {
		PixelUI.Clear(lobbyRows);
		int shown = 0;
		foreach (Lobby lobby in lastLobbies) {
			if (modeFilter.HasValue && LobbyManager.GetLobbyMode(lobby) != modeFilter.Value) continue;
			AddLobbyRow(lobby);
			shown++;
		}
		emptyText.gameObject.SetActive(shown == 0);
		if (shown == 0 && lastLobbies.Count > 0) emptyText.text = Loc.T("No lobbies with this mode. Try ALL, or create one!");
	}

	private void SetModeFilter(MatchMode? filter) {
		modeFilter = filter;
		RefreshFilterButtons();
		RebuildLobbyRows();
	}

	private void RefreshFilterButtons() {
		MatchMode?[] modes = { null, MatchMode.QuickMatch, MatchMode.Classic };
		for (int i = 0; i < filterButtons.Length; i++) {
			bool selected = modes[i] == modeFilter;
			Color active = modes[i] == MatchMode.Classic ? PixelUI.Orange : modes[i] == MatchMode.QuickMatch ? PixelUI.Blue : PixelUI.Cyan;
			filterButtons[i].SetFill(selected ? active : PixelUI.PanelLight);
		}
	}

	private void AddLobbyRow(Lobby lobby) {
		RectTransform row = PixelUI.Row(lobbyRows, "Lobby", 96f, PixelUI.PanelLight);

		TextMeshProUGUI name = PixelUI.Label(row, lobby.Name, 32f, PixelUI.Text, TextAlignmentOptions.Left);
		name.textWrappingMode = TextWrappingModes.NoWrap;
		name.overflowMode = TextOverflowModes.Ellipsis;
		PlaceInColumn(name.rectTransform, NameColumn);

		MatchMode mode = LobbyManager.GetLobbyMode(lobby);
		string modeText = mode == MatchMode.Classic ? Loc.T("Classic") : Loc.F("Quick Match {0}s", LobbyManager.GetLobbyQuickMatchSeconds(lobby));
		TextMeshProUGUI modeLabel = PixelUI.Label(row, modeText, 28f, mode == MatchMode.Classic ? PixelUI.Orange : PixelUI.Cyan, TextAlignmentOptions.Left);
		PlaceInColumn(modeLabel.rectTransform, ModeColumn);

		MapCatalog.MapInfo map = MapCatalog.FindByScene(LobbyManager.GetLobbyMap(lobby));
		TextMeshProUGUI mapLabel = PixelUI.Label(row, map != null ? map.displayName : "-", 28f, map != null ? map.accent : PixelUI.Muted,
			TextAlignmentOptions.Left);
		PlaceInColumn(mapLabel.rectTransform, MapColumn);

		int lobbyBots = LobbyManager.GetLobbyBots(lobby);
		string count = lobbyBots > 0 ? $"{lobby.Players.Count}+{lobbyBots} / {lobby.MaxPlayers}" : $"{lobby.Players.Count} / {lobby.MaxPlayers}";
		TextMeshProUGUI players = PixelUI.Label(row, count, 30f, PixelUI.Muted, TextAlignmentOptions.Left);
		PlaceInColumn(players.rectTransform, PlayersColumn);

		PixelButton join = PixelUI.Button(row, "JOIN", new Vector2(170f, 64f), PixelUI.Green, () => LobbyManager.Instance?.JoinLobby(lobby), 4f);
		PixelUI.Place(join.Rect, new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(170f, 64f));
		join.Rect.pivot = new Vector2(1f, 0.5f);
	}

	// Ship and map cards on the left. In a lobby the map is the host's choice, and only the host can change it.
	private void RefreshLoadout() {
		if (shipPreview == null) return;
		shipPreview.sprite = ShipSkins.Get(ShipSkins.SelectedIndex);

		bool inLobby = currentLobby != null;
		bool isHost = inLobby && currentLobby.HostId == AuthenticationService.Instance.PlayerId;
		MapCatalog.MapInfo map = inLobby ? MapCatalog.FindByScene(LobbyManager.GetLobbyMap(currentLobby)) ?? MapCatalog.Selected : MapCatalog.Selected;

		if (!mapPreviews.TryGetValue(map.sceneName, out Sprite preview)) {
			preview = MapCatalog.CreatePreview(map);
			mapPreviews[map.sceneName] = preview;
		}
		mapPreview.sprite = preview;
		PixelUI.SetPixelTextFit(mapName, map.displayName, 4f, mapNameRoom, map.accent, Color.Lerp(map.accent, Color.white, 0.4f));

		bool canChange = !inLobby || isHost;
		mapButton.gameObject.SetActive(canChange);
		mapNote.text = canChange ? string.Empty : Loc.T("The host picks the map");
	}

	// ---- Actions ----------------------------------------------------------------------------------------------

	private void CommitName(string value) {
		if (PlayerProfile.Instance == null) return;

		string name = PlayerProfile.CleanName(value);

		if (name.Length == 0 || name == PlayerProfile.Instance.PlayerName) {
			nameInput.SetTextWithoutNotify(PlayerProfile.Instance.PlayerName);
			return;
		}
		PlayerProfile.Instance.SetPlayerName(name);
	}

	private void HandleNameChanged(object sender, System.EventArgs e) {
		nameInput.SetTextWithoutNotify(PlayerProfile.Instance.PlayerName);
	}

	private void OpenMapMenu() {
		MapSelectMenu.Show(map => {
			if (currentLobby != null && LobbyManager.Instance != null && LobbyManager.Instance.IsHost()) {
				LobbyManager.Instance.SetLobbyMap(map.sceneName);
			}
			RefreshLoadout();
		});
	}

	private void OpenCreateDialog() {
		if (!LobbyManager.ServicesReady) {
			ShowStatus("Still connecting to online services. Try again in a moment.");
			return;
		}

		string owner = PlayerProfile.Instance != null ? PlayerProfile.Instance.PlayerName : "Pilot";
		createName.SetTextWithoutNotify($"{owner}'s room");
		createMaxPlayers = Mathf.Clamp(createMaxPlayers, 2, LobbyManager.MAX_PLAYERS);
		ChangeMaxPlayers(0);
		createPrivate = false;
		createVisibility.SetLabel("PUBLIC");
		createDialog.SetActive(true);
	}

	private void ChangeMaxPlayers(int delta) {
		createMaxPlayers = Mathf.Clamp(createMaxPlayers + delta, 2, LobbyManager.MAX_PLAYERS);
		PixelUI.SetPixelText(createPlayersValue, createMaxPlayers.ToString(), 6f, PixelUI.Yellow, PixelUI.Yellow);
	}

	private void ToggleVisibility() {
		createPrivate = !createPrivate;
		createVisibility.SetLabel(createPrivate ? "PRIVATE" : "PUBLIC");
		createVisibility.SetFill(createPrivate ? PixelUI.Purple : PixelUI.Blue);
	}

	private void CreateLobby() {
		string name = string.IsNullOrWhiteSpace(createName.text) ? "Astro Clash room" : createName.text.Trim();
		createDialog.SetActive(false);
		LobbyManager.Instance?.CreateLobby(name, createPrivate, createMaxPlayers);
		ShowStatus("Creating the lobby...");
	}

	private void QuickJoin() {
		if (LobbyManager.Instance == null) return;
		string owner = PlayerProfile.Instance != null ? PlayerProfile.Instance.PlayerName : "Pilot";
		LobbyManager.Instance.QuickJoin($"{owner}'s room");
		ShowStatus("Looking for a match...");
	}

	private void JoinByCode() {
		string code = codeInput.text.Trim().ToUpperInvariant();
		if (code.Length == 0) {
			ShowStatus("Type a lobby code first.");
			return;
		}
		LobbyManager.Instance?.JoinLobbyByCode(code);
		ShowStatus("Joining...");
	}

	private void StartGame() {
		if (GameSessionManager.Instance == null) return;

		ShowLaunch("LAUNCHING...");
		GameSessionManager.Instance.HostStartGame();
	}

	// ---- LAN --------------------------------------------------------------------------------------------------

	private void OpenLanDialog() {
		lanStatus.text = string.Empty;
		lanIp.SetTextWithoutNotify(SuggestedHostIp());
		lanDialog.SetActive(true);
	}

	// While the LAN window is open, keep looking for rooms and list them.
	private void UpdateLanFinder() {
		bool look = lanDialog.activeSelf && !LanRoom.IsOpen;
		if (look != lanScanning) {
			lanScanning = look;
			if (look) LanDiscovery.StartScanning();
			else LanDiscovery.StopScanning();
			lanShownVersion = -1;
		}
		if (!look || lanShownVersion == LanDiscovery.Version) return;
		lanShownVersion = LanDiscovery.Version;

		for (int i = lanRoomRows.childCount - 1; i >= 0; i--) {
			Transform child = lanRoomRows.GetChild(i);
			if (child != lanRoomsEmpty.transform) Destroy(child.gameObject);
		}
		lanRoomsEmpty.gameObject.SetActive(LanDiscovery.Rooms.Count == 0);

		// Only the network part typed so far: fill in the first room found, so JOIN works right away.
		string typed = lanIp.text.Trim();
		if (LanDiscovery.Rooms.Count > 0 && !lanIp.isFocused && (typed.Length == 0 || typed.EndsWith("."))) {
			lanIp.SetTextWithoutNotify(LanDiscovery.Rooms[0].ip);
		}

		const float rowHeight = 64f;
		const float gap = 8f;
		int shown = Mathf.Min(LanDiscovery.Rooms.Count, 4);
		for (int i = 0; i < shown; i++) {
			LanDiscovery.Room room = LanDiscovery.Rooms[i];
			Image row = PixelUI.Frame(lanRoomRows, "LanRoomRow", PixelUI.PanelLight, PixelUI.Border);
			row.rectTransform.anchorMin = new Vector2(0f, 1f);
			row.rectTransform.anchorMax = new Vector2(1f, 1f);
			row.rectTransform.pivot = new Vector2(0.5f, 1f);
			row.rectTransform.offsetMin = new Vector2(12f, -12f - i * (rowHeight + gap) - rowHeight);
			row.rectTransform.offsetMax = new Vector2(-12f, -12f - i * (rowHeight + gap));

			// Room name on top, players and match settings underneath, so nothing wraps in the middle of a phrase.
			string players = room.players == 1 ? Loc.F("{0} player", room.players) : Loc.F("{0} players", room.players);
			string people = room.bots > 0 ? Loc.F("{0} + {1} bots", players, room.bots) : players;
			TextMeshProUGUI label = PixelUI.Label(row.rectTransform, Loc.F("{0}'s room", room.host), 26f, PixelUI.Text, TextAlignmentOptions.BottomLeft);
			PixelUI.Stretch(label.rectTransform);
			label.rectTransform.offsetMin = new Vector2(20f, rowHeight / 2f);
			label.rectTransform.offsetMax = new Vector2(-190f, -2f);
			TextMeshProUGUI details = PixelUI.Label(row.rectTransform, $"{people}   ·   {room.summary}", 22f, PixelUI.Muted, TextAlignmentOptions.TopLeft);
			PixelUI.Stretch(details.rectTransform);
			details.rectTransform.offsetMin = new Vector2(20f, 2f);
			details.rectTransform.offsetMax = new Vector2(-190f, -rowHeight / 2f);

			string ip = room.ip;
			PixelButton join = PixelUI.Button(row.rectTransform, "JOIN", new Vector2(160f, 50f), PixelUI.Green, () => JoinLanAt(ip), 4f);
			PixelUI.Place(join.Rect, new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(160f, 50f));
		}
	}

	private void JoinLanAt(string ip) {
		lanIp.SetTextWithoutNotify(ip);
		JoinLan();
	}

	// The host is on the same Wi-Fi, so its address almost always starts like this device's: keep the last
	// address typed if it is on this network, otherwise fill in the network part ("192.168.133.") so only
	// the last number is left to type.
	private static string SuggestedHostIp() {
		string mine = GameMenu.LocalIpAddress();
		int lastDot = mine.LastIndexOf('.');
		if (lastDot <= 0) return PlayerPrefs.GetString(GameMenu.LastIpKey, string.Empty);

		string network = mine.Substring(0, lastDot + 1);
		string last = PlayerPrefs.GetString(GameMenu.LastIpKey, string.Empty);
		return last.StartsWith(network) && last != mine ? last : network;
	}

	// Points the transport at a plain IP address (instead of Unity Relay) and remembers what was typed.
	private bool ApplyLanAddress(out NetworkManager nm) {
		nm = NetworkManager.Singleton;
		UnityTransport transport = nm != null ? nm.GetComponent<UnityTransport>() : null;
		if (transport == null) {
			lanStatus.text = Loc.T("No network manager in this scene.");
			return false;
		}
		if (nm.IsListening) nm.Shutdown();

		string ip = string.IsNullOrWhiteSpace(lanIp.text) ? "127.0.0.1" : lanIp.text.Trim();
		ushort port = GameMenu.DefaultPort;

		// The host listens on every network interface so phones on the same Wi-Fi can reach it.
		transport.SetConnectionData(ip, port, "0.0.0.0");

		PlayerPrefs.SetString(GameMenu.LastIpKey, ip);
		PlayerPrefs.Save();
		return true;
	}

	// The LAN choices are saved on this device and used when this device hosts.
	public static MatchSettingsPanel.Values SavedLanValues() {
		return new MatchSettingsPanel.Values {
			mode = MatchRules.SavedMode,
			seconds = MatchRules.SavedQuickMatchSeconds,
			bots = Bots.SavedLanCount,
			level = Bots.SavedLevel,
			maxBots = Bots.MaxBots
		};
	}

	public static void SaveLanValues(MatchSettingsPanel.Values values) {
		MatchRules.SavedMode = values.mode;
		MatchRules.SavedQuickMatchSeconds = values.seconds;
		Bots.SavedLanCount = values.bots;
		Bots.SavedLevel = values.level;
	}

	private void OpenLanSettings() {
		MatchSettingsPanel.Show(SavedLanValues(), true, values => {
			SaveLanValues(values);
			RefreshLanSummary();
		});
	}

	private void RefreshLanSummary() {
		lanSummary.text = MatchSettingsPanel.Summary(SavedLanValues());
	}

	private void HostLan() {
		if (!ApplyLanAddress(out NetworkManager nm)) return;
		Bots.RequestedBots = Bots.SavedLanCount;
		Bots.Level = Bots.SavedLevel;
		MatchRules.BeginSession(MatchRules.SavedMode);
		MatchRules.QuickMatchSeconds = MatchRules.SavedQuickMatchSeconds;

		if (!nm.StartHost()) {
			lanStatus.text = Loc.T("Could not host. Is the port already in use?");
			return;
		}

		// Wait in the room for the others; the host starts the match from there.
		lanDialog.SetActive(false);
		LanRoom.OpenAsHost();
	}

	// The LAN room closed with a reason (the host left, or the host could not be reached): back to the LAN window.
	public static void ShowLanMessage(string message) {
		if (instance == null) return;
		instance.lanDialog.SetActive(true);
		instance.lanStatus.text = Loc.T(message);
	}

	// ---- Practice ---------------------------------------------------------------------------------------------

	// PRACTICE on the title screen: host a private match on this device only, against 3 bots, using the
	// mode, time and bot level saved for LAN play. No other player can join (it only listens on this device).
	private const ushort PracticePort = 7790;
	// The Practice setup (MatchSettingsPanel.ShowPractice) remembers its own choices on this device.
	public static MatchSettingsPanel.Values SavedPracticeValues() {
		return new MatchSettingsPanel.Values {
			mode = MatchRules.SavedMode,
			seconds = MatchRules.SavedQuickMatchSeconds,
			bots = Bots.SavedPracticeCount,
			level = Bots.SavedLevel,
			maxBots = Bots.MaxBots
		};
	}

	// PRACTICE on the title screen and in the offline lobby: choose mode, time, bots and level, then START.
	// `beforeStart` runs first when START is pressed (the title screen fades itself out).
	public static void OpenPracticeSetup(System.Action beforeStart = null) {
		MatchSettingsPanel.ShowPractice(SavedPracticeValues(), values => {
			MatchRules.SavedMode = values.mode;
			MatchRules.SavedQuickMatchSeconds = values.seconds;
			Bots.SavedPracticeCount = values.bots;
			Bots.SavedLevel = values.level;
			beforeStart?.Invoke();
			StartPractice();
		});
	}

	public static void StartPractice() {
		if (instance != null) instance.HostPractice();
	}

	private void HostPractice() {
		NetworkManager nm = NetworkManager.Singleton;
		UnityTransport transport = nm != null ? nm.GetComponent<UnityTransport>() : null;
		if (transport == null) {
			ShowStatus("No network manager in this scene.");
			return;
		}
		if (currentLobby != null) LobbyManager.Instance?.LeaveLobby();
		if (nm.IsListening) nm.Shutdown();

		transport.SetConnectionData("127.0.0.1", PracticePort, "127.0.0.1");
		Bots.RequestedBots = Bots.SavedPracticeCount;
		Bots.Level = Bots.SavedLevel;
		MatchRules.BeginSession(MatchRules.SavedMode);
		MatchRules.QuickMatchSeconds = MatchRules.SavedQuickMatchSeconds;

		if (!nm.StartHost()) {
			ShowStatus("Could not start practice. Try again in a moment.");
			return;
		}
		ShowLaunch("PRACTICE");
		MainMenu.ShowOnNextVisit = true;
		nm.SceneManager.LoadScene(MapCatalog.Selected.sceneName, LoadSceneMode.Single);
	}

	private void JoinLan() {
		// Only the network part filled in (or nothing): the host's last number is still missing.
		string typed = lanIp.text.Trim();
		if (!System.Net.IPAddress.TryParse(typed, out System.Net.IPAddress parsed) || typed.Split('.').Length != 4) {
			lanStatus.text = Loc.T("Type the host's full address, shown in its LAN room.");
			return;
		}
		if (!ApplyLanAddress(out NetworkManager nm)) return;

		if (!nm.StartClient()) {
			lanStatus.text = Loc.T("Could not start the connection.");
			return;
		}

		// Wait in the host's room; the match loads for everyone when the host presses START.
		lanDialog.SetActive(false);
		LanRoom.OpenAsClient();
	}

	private void ShowLaunch(string text) {
		PixelUI.SetPixelText(launchText, text, 9f, PixelUI.Yellow, PixelUI.Orange);
		(string en, string vi) tip = LoadingTips[Random.Range(0, LoadingTips.Length)];
		launchTip.text = Loc.Pick(tip.en, tip.vi);
		launchStartedAt = Time.unscaledTime;
		launchOverlay.SetActive(true);
	}

	private void Back() {
		if (currentLobby != null) LobbyManager.Instance?.LeaveLobby();
		MainMenu.Show();
	}

	private void ShowStatus(string message) {
		statusText.text = Loc.T(message);
		statusText.gameObject.SetActive(true);
		statusHideAt = Time.unscaledTime + StatusSeconds;
	}

	// ---- LobbyManager events ----------------------------------------------------------------------------------

	private void HandleJoinedLobby(object sender, LobbyManager.LobbyEventArgs e) {
		if (e.lobby != null) ShowRoom(e.lobby);
	}

	private void HandleLeftLobby(object sender, System.EventArgs e) {
		ShowBrowse();
	}

	private void HandleKicked(object sender, LobbyManager.LobbyEventArgs e) {
		ShowBrowse();
		ShowStatus("You are no longer in that lobby.");
	}

	private void HandleLobbyList(object sender, LobbyManager.LobbyListEventArgs e) {
		lastLobbies = e.lobbyList ?? new List<Lobby>();
		if (browseView.activeSelf) RebuildLobbyRows();
	}

	private void HandleGameStarted(object sender, System.EventArgs e) {
		ShowLaunch("LAUNCHING...");
	}

	// The match did not start (Relay or lobby error): close the launch screen and tell the player why.
	private void HandleStartFailed(string message) {
		launchOverlay.SetActive(false);
		ShowStatus(message);
	}
}
