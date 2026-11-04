using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The LAN waiting room. HOST opens it in the lobby instead of starting the match right away: the others on
// the same Wi-Fi find it in their LAN PLAY window (LanDiscovery), and it lists who has joined and the match
// settings. The host
// presses START when everyone is in, and the whole room loads the map together. JOIN opens the same room
// on the other devices ("waiting for the host").
// Names travel in two named messages of its own (a joining player says hello, the host sends the list);
// nothing else on the network changes. Kept across scene loads, so a client that reloads the lobby while
// it syncs with the host keeps its room; it closes itself once a match scene loads or the network stops.
public class LanRoom : MonoBehaviour {
	private const int SortingOrder = 240; // above the lobby and title screen, below match settings (270) and Settings (300)
	private const string HelloMessage = "AstroClash.LanHello";
	private const string RosterMessage = "AstroClash.LanRoster";
	private const float RosterInterval = 1f;
	private const float ConnectTimeoutSeconds = 15f;

	private static LanRoom instance;

	public static bool IsOpen => instance != null;

	private bool isHost;
	private bool connected;
	private float openedAt;
	private float nextRosterAt;
	private CustomMessagingManager registered;
	private NetworkManager subscribed;

	// Host: everyone's name. Clients: the last list the host sent.
	private readonly Dictionary<ulong, string> names = new Dictionary<ulong, string>();
	private readonly List<string> roster = new List<string>();
	private string summary = string.Empty;
	private int bots;

	private Image title;
	private TextMeshProUGUI matchText;
	private PixelButton changeButton;
	private TextMeshProUGUI playersText;
	private TextMeshProUGUI waitingText;
	private PixelButton startButton;
	private string shownPlayers;

	// ---- Opening and closing -----------------------------------------------------------------------------------

	// Call right after NetworkManager.StartHost / StartClient succeeded.
	public static void OpenAsHost() => Open(true);
	public static void OpenAsClient() => Open(false);

	private static void Open(bool host) {
		if (instance != null) Destroy(instance.gameObject);
		GameObject go = new GameObject("LanRoom");
		DontDestroyOnLoad(go);
		instance = go.AddComponent<LanRoom>();
		instance.isHost = host;
		instance.openedAt = Time.unscaledTime;
		instance.Build();
		instance.Subscribe();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		instance = null; // the editor keeps static values between Play sessions in this project
	}

	private void OnEnable() {
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDisable() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
		if (isHost) LanDiscovery.StopAnswering();
		if (subscribed != null) {
			subscribed.OnClientConnectedCallback -= OnClientConnected;
			subscribed.OnClientDisconnectCallback -= OnClientDisconnected;
		}
		if (registered != null && NetworkManager.Singleton != null && NetworkManager.Singleton.CustomMessagingManager == registered) {
			registered.UnregisterNamedMessageHandler(HelloMessage);
			registered.UnregisterNamedMessageHandler(RosterMessage);
		}
	}

	// The match has started (a map loaded): the room's job is done.
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		if (scene.name != SceneName.LobbyScene.ToString()) Destroy(gameObject);
	}

	// LEAVE (or Back): closes the room for the host and everyone in it.
	private void Leave() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm != null && nm.IsListening) nm.Shutdown();
		Destroy(gameObject);
	}

	// ---- Network -----------------------------------------------------------------------------------------------

	private void Subscribe() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null) return;
		subscribed = nm;
		nm.OnClientConnectedCallback += OnClientConnected;
		nm.OnClientDisconnectCallback += OnClientDisconnected;
		EnsureRegistered(nm);

		if (isHost) {
			connected = true;
			names[nm.LocalClientId] = LocalName();
			SendRoster();
			// Let LAN PLAY windows on the same Wi-Fi find this room.
			LanDiscovery.StartAnswering(DescribeForFinder);
		}
	}

	// name|players|bots|summary|port, for LanDiscovery.
	private string DescribeForFinder() {
		string Clean(string text) => (text ?? string.Empty).Replace('|', '/');
		return $"{Clean(LocalName())}|{roster.Count}|{bots}|{Clean(summary)}|{GameMenu.DefaultPort}";
	}

	private void EnsureRegistered(NetworkManager nm) {
		if (nm.CustomMessagingManager == null || nm.CustomMessagingManager == registered) return;
		nm.CustomMessagingManager.RegisterNamedMessageHandler(HelloMessage, OnHello);
		nm.CustomMessagingManager.RegisterNamedMessageHandler(RosterMessage, OnRoster);
		registered = nm.CustomMessagingManager;
	}

	private static string LocalName() {
		return PlayerProfile.Instance != null ? PlayerProfile.Instance.PlayerName : "Pilot";
	}

	private void OnClientConnected(ulong clientId) {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null) return;

		if (isHost) {
			// A name shows up as soon as the player says hello; until then a placeholder.
			if (!names.ContainsKey(clientId)) names[clientId] = Loc.F("Player {0}", clientId);
			SendRoster();
		} else if (clientId == nm.LocalClientId) {
			connected = true;
			EnsureRegistered(nm);
			using FastBufferWriter writer = new FastBufferWriter(256, Allocator.Temp);
			writer.WriteValueSafe(LocalName());
			nm.CustomMessagingManager.SendNamedMessage(HelloMessage, NetworkManager.ServerClientId, writer);
		}
	}

	private void OnClientDisconnected(ulong clientId) {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null) return;

		if (isHost) {
			names.Remove(clientId);
			SendRoster();
			return;
		}
		if (clientId != nm.LocalClientId) return;

		// This device lost the room: either it never got in, or the host closed it.
		string message = connected
			? "The host closed the room."
			: "Could not reach the host. Check the IP and that both devices are on the same Wi-Fi.";
		Destroy(gameObject);
		LobbyScreen.ShowLanMessage(message);
	}

	private void OnHello(ulong senderId, FastBufferReader reader) {
		if (!isHost) return;
		reader.ReadValueSafe(out string name);
		name = PlayerProfile.CleanName(name);
		names[senderId] = name.Length > 0 ? name : Loc.F("Player {0}", senderId);
		SendRoster();
	}

	// Host: the names in join order, the bot count and the match summary, to everyone.
	private void SendRoster() {
		NetworkManager nm = NetworkManager.Singleton;
		if (!isHost || nm == null || !nm.IsListening) return;
		nextRosterAt = Time.unscaledTime + RosterInterval;

		roster.Clear();
		foreach (ulong id in nm.ConnectedClientsIds) {
			roster.Add(names.TryGetValue(id, out string name) ? name : Loc.F("Player {0}", id));
		}
		MatchSettingsPanel.Values values = LobbyScreen.SavedLanValues();
		bots = values.bots;
		summary = MatchSettingsPanel.Summary(values);

		if (nm.CustomMessagingManager == null) return;
		using FastBufferWriter writer = new FastBufferWriter(4096, Allocator.Temp);
		writer.WriteValueSafe(roster.Count);
		foreach (string name in roster) writer.WriteValueSafe(name);
		writer.WriteValueSafe(bots);
		writer.WriteValueSafe(summary);
		nm.CustomMessagingManager.SendNamedMessageToAll(RosterMessage, writer);
	}

	private void OnRoster(ulong senderId, FastBufferReader reader) {
		if (isHost) return;
		reader.ReadValueSafe(out int count);
		roster.Clear();
		for (int i = 0; i < count; i++) {
			reader.ReadValueSafe(out string name);
			roster.Add(name);
		}
		reader.ReadValueSafe(out bots);
		reader.ReadValueSafe(out summary);
	}

	// Host: START. Takes the settings as they are now and loads the map for the whole room.
	private void StartMatch() {
		NetworkManager nm = NetworkManager.Singleton;
		if (!isHost || nm == null || !nm.IsListening) return;

		Bots.RequestedBots = Bots.SavedLanCount;
		Bots.Level = Bots.SavedLevel;
		MatchRules.BeginSession(MatchRules.SavedMode);
		MatchRules.QuickMatchSeconds = MatchRules.SavedQuickMatchSeconds;

		startButton.SetInteractable(false);
		PixelUI.SetPixelText(title, "LAUNCHING...", 6f, PixelUI.Yellow, PixelUI.Orange);
		ScreenFx.FadeOutThen(() => nm.SceneManager.LoadScene(MapCatalog.Selected.sceneName, LoadSceneMode.Single));
	}

	private void OpenSettings() {
		MatchSettingsPanel.Show(LobbyScreen.SavedLanValues(), true, values => {
			LobbyScreen.SaveLanValues(values);
			SendRoster();
		});
	}

	// ---- Every frame -------------------------------------------------------------------------------------------

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening) {
			// Shut down from somewhere else (or never started).
			Destroy(gameObject);
			return;
		}
		EnsureRegistered(nm);

		if (isHost && Time.unscaledTime >= nextRosterAt) SendRoster();
		if (!isHost && !connected && Time.unscaledTime - openedAt > ConnectTimeoutSeconds) {
			nm.Shutdown();
			Destroy(gameObject);
			LobbyScreen.ShowLanMessage("Could not reach the host. Check the IP and that both devices are on the same Wi-Fi.");
			return;
		}

		RefreshView();
	}

	private void RefreshView() {
		matchText.text = summary;

		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < roster.Count; i++) {
			string tag = i == 0 ? Loc.T("  (host)") : string.Empty;
			string color = i == 0 ? "#ffd166" : "#e8eef7";
			sb.AppendLine($"<color={color}>{i + 1}.  {roster[i]}{tag}</color>");
		}
		if (bots > 0) sb.AppendLine($"<color=#8a96b0>+ {Loc.F(bots > 1 ? "{0} bots" : "{0} bot", bots)}</color>");
		if (!connected) sb.AppendLine(Loc.T("Connecting..."));
		string players = sb.ToString();
		if (players != shownPlayers) {
			shownPlayers = players;
			playersText.text = players;
		}

		// START needs someone to play with: another player or a bot.
		if (isHost) startButton.SetInteractable(roster.Count + bots >= 2);
		waitingText.text = Loc.T(isHost
			? (roster.Count + bots >= 2 ? "Press START when everyone is in." : "Waiting for players to join...")
			: connected ? "Waiting for the host to start..." : "Connecting to the host...");
	}

	// ---- Build -------------------------------------------------------------------------------------------------

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "LanRoomCanvas", SortingOrder);
		PixelUI.Fill(screen.parent, "Dim", new Color(0f, 0f, 0f, 0.85f)).transform.SetAsFirstSibling();

		RectTransform window = PixelUI.Window(screen, "LanRoomWindow", "LAN ROOM", new Vector2(1100f, 900f), PixelUI.Cyan);
		title = window.Find("TitleBar").GetChild(0).GetComponent<Image>(); // the pixel title, reused for LAUNCHING

		// Where the others connect to (host), or the room this device joined (client).
		NetworkManager nm = NetworkManager.Singleton;
		string ip = isHost ? GameMenu.LocalIpAddress() : (nm != null && nm.TryGetComponent(out Unity.Netcode.Transports.UTP.UnityTransport t) ? t.ConnectionData.Address : "?");
		// Others find the room on their own (LanDiscovery); the address stays as a small fallback to copy.
		TextMeshProUGUI how = PixelUI.Label(window, isHost
			? "Others on this Wi-Fi open LAN PLAY and tap JOIN next to this room."
			: "You are in the room. The host starts the match.", 30f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(how.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(1000f, 44f));
		if (isHost) {
			TextMeshProUGUI address = PixelUI.Label(window, string.Empty, 22f, PixelUI.Muted, TextAlignmentOptions.Center);
			CopyOnTap.Attach(address, Loc.F("Not showing up? Address {0} (tap to copy)", ip), ip);
			PixelUI.Place(address.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -152f), new Vector2(1000f, 32f));
		}

		Image matchLabel = PixelUI.PixelText(window, "MATCH", 4f, PixelUI.Text);
		PixelUI.Place(matchLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -215f), matchLabel.rectTransform.sizeDelta);
		matchText = PixelUI.Label(window, string.Empty, 28f, PixelUI.Cyan, TextAlignmentOptions.Left);
		PixelUI.Place(matchText.rectTransform, new Vector2(0f, 1f), new Vector2(220f, -205f), new Vector2(560f, 44f));
		changeButton = PixelUI.Button(window, "CHANGE", new Vector2(220f, 76f), PixelUI.Purple, OpenSettings, 4f);
		PixelUI.Place(changeButton.Rect, new Vector2(1f, 1f), new Vector2(-60f, -192f), new Vector2(220f, 76f));
		changeButton.gameObject.SetActive(isHost);

		Image playersLabel = PixelUI.PixelText(window, "PLAYERS", 4f, PixelUI.Text);
		PixelUI.Place(playersLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -300f), playersLabel.rectTransform.sizeDelta);
		Image board = PixelUI.Frame(window, "Players", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(board.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -345f), new Vector2(980f, 330f));
		playersText = PixelUI.Label(board.rectTransform, string.Empty, 32f, PixelUI.Text, TextAlignmentOptions.TopLeft);
		PixelUI.Stretch(playersText.rectTransform, 24f);

		waitingText = PixelUI.Label(window, string.Empty, 28f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(waitingText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(1000f, 44f));

		PixelButton leave = PixelUI.Button(window, "LEAVE", new Vector2(300f, 96f), PixelUI.Red, Leave, 5f);
		PixelUI.Place(leave.Rect, new Vector2(0.5f, 0f), new Vector2(isHost ? -180f : 0f, 36f), new Vector2(300f, 96f));
		startButton = PixelUI.Button(window, "START", new Vector2(300f, 96f), PixelUI.Green, StartMatch, 6f);
		PixelUI.Place(startButton.Rect, new Vector2(0.5f, 0f), new Vector2(180f, 36f), new Vector2(300f, 96f));
		startButton.gameObject.SetActive(isHost);

		BackButton.Register(this, SortingOrder, () => true, Leave);
		RefreshView();
	}
}
