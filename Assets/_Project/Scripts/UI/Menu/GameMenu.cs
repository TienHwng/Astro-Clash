using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menus for the game scenes that are started directly (LAN / IP play), in the shared pixel style.
// Before connecting: a LAN PLAY window (HOST / JOIN with IP and port, plus SHIP, POWER-UPS, SETTINGS).
// During the match: only a small MENU button in the top-left corner, which opens RESUME / POWER-UPS /
// SETTINGS / LEAVE. The ship is locked in once the match starts, so SHIP is only offered before connecting. It replaces the old HOST / CLIENT / JOIN / EXIT buttons, which are hidden.
public class GameMenu : MonoBehaviour {
	private const int SortingOrder = 95; // above the on-screen controls (90), below the result screen (100)
	public const string LastIpKey = "Lan.LastIp";
	public const string LastPortKey = "Lan.LastPort";
	public const ushort DefaultPort = 7777;

	private GameObject connectWindow;
	private GameObject menuButton;
	private GameObject pauseWindow;
	private TMP_InputField ipInput;
	private TMP_InputField portInput;
	private TextMeshProUGUI statusText;
	private TextMeshProUGUI matchSummary;
	private bool wasListening;
	private TextMeshProUGUI pausedNote;
	private TextMeshProUGUI pingText;
	private float nextPingAt;
	private bool pausedGame;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
		TryCreate();
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		TryCreate();
	}

	// Only scenes that still carry the old HOST / JOIN panel are played this way.
	private static void TryCreate() {
		NetworkManagerUI oldPanel = FindFirstObjectByType<NetworkManagerUI>();
		if (oldPanel == null || FindFirstObjectByType<GameMenu>() != null) return;

		Canvas oldCanvas = oldPanel.GetComponentInParent<Canvas>(true);
		(oldCanvas != null ? oldCanvas.rootCanvas.gameObject : oldPanel.gameObject).SetActive(false);

		new GameObject("GameMenu").AddComponent<GameMenu>();
	}

	private void Awake() {
		Build();
		RefreshState();
		// Back closes the in-match MENU, or opens it when nothing else is on screen.
		BackButton.Register(this, SortingOrder + 1, () => pauseWindow.activeSelf, () => pauseWindow.SetActive(false));
		BackButton.Register(this, 1, () => wasListening && !pauseWindow.activeSelf, () => pauseWindow.SetActive(true));
	}

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		bool listening = nm != null && nm.IsListening;
		if (listening != wasListening) RefreshState();
		if (MatchHud.ConnectionLostShown && connectWindow.activeSelf) connectWindow.SetActive(false);
		UpdatePause(nm);
		UpdatePing(nm);
	}

	private void OnDestroy() {
		if (pausedGame) Time.timeScale = 1f;
	}

	// Alone on the host (practice, or nobody has joined yet), the game stops while the menu is open.
	private static bool PlayingAlone(NetworkManager nm) {
		return nm != null && nm.IsListening && nm.IsServer && nm.ConnectedClientsIds.Count <= 1;
	}

	private void UpdatePause(NetworkManager nm) {
		bool pause = pauseWindow.activeSelf && PlayingAlone(nm);
		pausedNote.gameObject.SetActive(pause);
		if (pause == pausedGame) return;
		pausedGame = pause;
		Time.timeScale = pause ? 0f : 1f;
	}

	// Round-trip time to the host, under the MENU button. The host itself has no ping to show.
	private void UpdatePing(NetworkManager nm) {
		bool show = nm != null && nm.IsListening && !nm.IsServer && nm.IsConnectedClient;
		pingText.gameObject.SetActive(show);
		if (!show || Time.unscaledTime < nextPingAt) return;
		nextPingAt = Time.unscaledTime + 0.5f;

		UnityTransport transport = nm.GetComponent<UnityTransport>();
		if (transport == null) return;
		ulong rtt = transport.GetCurrentRtt(NetworkManager.ServerClientId);
		pingText.text = $"PING {rtt} ms";
		pingText.color = rtt < 80 ? PixelUI.Green : rtt < 160 ? PixelUI.Yellow : PixelUI.Red;
	}

	private void RefreshState() {
		NetworkManager nm = NetworkManager.Singleton;
		wasListening = nm != null && nm.IsListening;

		// After the host leaves, the HOST LEFT panel takes over; the old LAN window must not pop up behind it.
		connectWindow.SetActive(!wasListening && !MatchHud.ConnectionLostShown);
		menuButton.SetActive(wasListening);
		if (!wasListening) pauseWindow.SetActive(false);
	}

	// ---- Build ------------------------------------------------------------------------------------------------

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "GameMenuCanvas", SortingOrder);
		Transform canvas = screen.parent;

		BuildConnectWindow(canvas);
		BuildPauseWindow(canvas);

		PixelButton menu = PixelUI.Button(screen, "MENU", new Vector2(200f, 80f), PixelUI.PanelLight, () => pauseWindow.SetActive(true));
		// Top-right, next to the mini map; the top-left corner holds the health and dash bars.
		PixelUI.Place(menu.Rect, new Vector2(1f, 1f), new Vector2(-(30f + PlayerStatusHud.MiniMapWidth + 20f), -30f), new Vector2(200f, 80f));
		menuButton = menu.gameObject;

		pingText = PixelUI.Label(menu.Rect, string.Empty, 24f, PixelUI.Green, TextAlignmentOptions.Center);
		PixelUI.Place(pingText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, -40f), new Vector2(220f, 34f));
		pingText.rectTransform.pivot = new Vector2(0.5f, 0f);
		pingText.outlineWidth = 0.25f;
		pingText.outlineColor = new Color32(0x0a, 0x0d, 0x17, 255);
		pingText.gameObject.SetActive(false);
	}

	private void BuildConnectWindow(Transform canvas) {
		RectTransform root = PixelUI.NewRect(canvas, "ConnectWindow");
		PixelUI.Stretch(root);
		PixelUI.Fill(root, "Dim", new Color(0f, 0f, 0f, 0.55f));
		connectWindow = root.gameObject;

		RectTransform window = PixelUI.Window(root, "LanWindow", "LAN PLAY", new Vector2(980f, 870f), PixelUI.Cyan);

		Image ipLabel = PixelUI.PixelText(window, "HOST IP", 4f, PixelUI.Text);
		PixelUI.Place(ipLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -150f), ipLabel.rectTransform.sizeDelta);
		ipInput = PixelUI.InputField(window, new Vector2(560f, 80f), "192.168.1.10", PlayerPrefs.GetString(LastIpKey, "127.0.0.1"), 64);
		PixelUI.Place((RectTransform)ipInput.transform, new Vector2(1f, 1f), new Vector2(-60f, -130f), new Vector2(560f, 80f));

		Image portLabel = PixelUI.PixelText(window, "PORT", 4f, PixelUI.Text);
		PixelUI.Place(portLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -260f), portLabel.rectTransform.sizeDelta);
		portInput = PixelUI.InputField(window, new Vector2(560f, 80f), DefaultPort.ToString(),
			PlayerPrefs.GetInt(LastPortKey, DefaultPort).ToString(), 5);
		portInput.contentType = TMP_InputField.ContentType.IntegerNumber;
		PixelUI.Place((RectTransform)portInput.transform, new Vector2(1f, 1f), new Vector2(-60f, -240f), new Vector2(560f, 80f));

		Image matchLabel = PixelUI.PixelText(window, "MATCH", 4f, PixelUI.Text);
		PixelUI.Place(matchLabel.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -370f), matchLabel.rectTransform.sizeDelta);
		matchSummary = PixelUI.Label(window, string.Empty, 28f, PixelUI.Cyan, TextAlignmentOptions.Left);
		PixelUI.Place(matchSummary.rectTransform, new Vector2(0f, 1f), new Vector2(220f, -362f), new Vector2(460f, 44f));
		PixelButton change = PixelUI.Button(window, "CHANGE", new Vector2(220f, 80f), PixelUI.Purple, OpenSettings, 4f);
		PixelUI.Place(change.Rect, new Vector2(1f, 1f), new Vector2(-60f, -350f), new Vector2(220f, 80f));
		RefreshSummary();

		TextMeshProUGUI myIp = PixelUI.Label(window, Loc.F("This device: {0}", LocalIpAddress()), 28f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(myIp.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -455f), new Vector2(880f, 40f));

		PixelButton host = PixelUI.Button(window, "HOST A ROOM", new Vector2(380f, 100f), PixelUI.Green, Host, 6f);
		PixelUI.Place(host.Rect, new Vector2(0.5f, 1f), new Vector2(-210f, -520f), new Vector2(380f, 100f));
		PixelButton join = PixelUI.Button(window, "JOIN", new Vector2(380f, 100f), PixelUI.Blue, Join, 6f);
		PixelUI.Place(join.Rect, new Vector2(0.5f, 1f), new Vector2(210f, -520f), new Vector2(380f, 100f));

		statusText = PixelUI.Label(window, string.Empty, 28f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(statusText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -632f), new Vector2(880f, 40f));

		// Small row: loadout, items and settings.
		const float buttonWidth = 240f;
		const float rowWidth = 3 * buttonWidth + 2 * 16f;
		float x = -rowWidth / 2f + buttonWidth / 2f;
		AddRowButton(window, "SHIP", PixelUI.Blue, ref x, buttonWidth, ShipSkinMenu.Show);
		AddRowButton(window, "ITEMS", PixelUI.Purple, ref x, buttonWidth, PowerUpGuideMenu.Show);
		AddRowButton(window, "SETTINGS", PixelUI.PanelLight, ref x, buttonWidth, SettingsPanel.Show);
	}

	private static void AddRowButton(RectTransform parent, string label, Color fill, ref float x, float width, System.Action onClick) {
		PixelButton button = PixelUI.Button(parent, label, new Vector2(width, 76f), fill, () => onClick(), 4f);
		PixelUI.Place(button.Rect, new Vector2(0.5f, 0f), new Vector2(x, 36f), new Vector2(width, 76f));
		button.Rect.pivot = new Vector2(0.5f, 0f);
		x += width + 16f;
	}

	private void BuildPauseWindow(Transform canvas) {
		RectTransform root = PixelUI.NewRect(canvas, "PauseWindow");
		PixelUI.Stretch(root);
		PixelUI.Fill(root, "Dim", PixelUI.Dim);
		pauseWindow = root.gameObject;

		RectTransform window = PixelUI.Window(root, "MenuWindow", "MENU", new Vector2(620f, 840f), PixelUI.Yellow);
		string[] labels = { "RESUME", "POWER-UPS", "CONTROLS LAYOUT", "SETTINGS", "LEAVE" };
		Color[] fills = { PixelUI.Green, PixelUI.Purple, PixelUI.Blue, PixelUI.PanelLight, PixelUI.Red };
		System.Action[] actions = {
			() => pauseWindow.SetActive(false),
			PowerUpGuideMenu.Show,
			() => {
				pauseWindow.SetActive(false);
				MobileControls.BeginLayoutEdit();
			},
			SettingsPanel.Show,
			Leave
		};

		for (int i = 0; i < labels.Length; i++) {
			System.Action action = actions[i];
			PixelButton button = PixelUI.Button(window, labels[i], new Vector2(460f, 96f), fills[i], () => action(), 5f);
			PixelUI.Place(button.Rect, new Vector2(0.5f, 1f), new Vector2(0f, -130f - i * 120f), new Vector2(460f, 96f));
		}
		pausedNote = PixelUI.Label(window, "Game paused", 28f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(pausedNote.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(560f, 40f));
		pausedNote.gameObject.SetActive(false);
		pauseWindow.SetActive(false);
	}

	// ---- Actions ----------------------------------------------------------------------------------------------

	private bool ApplyAddress() {
		NetworkManager nm = NetworkManager.Singleton;
		UnityTransport transport = nm != null ? nm.GetComponent<UnityTransport>() : null;
		if (transport == null) {
			statusText.text = Loc.T("No network manager in this scene.");
			return false;
		}

		string ip = ipInput.text.Trim();
		if (!string.IsNullOrEmpty(ip)) transport.ConnectionData.Address = ip;
		if (ushort.TryParse(portInput.text.Trim(), out ushort port)) transport.ConnectionData.Port = port;

		PlayerPrefs.SetString(LastIpKey, transport.ConnectionData.Address);
		PlayerPrefs.SetInt(LastPortKey, transport.ConnectionData.Port);
		PlayerPrefs.Save();
		return true;
	}

	private void OpenSettings() {
		MatchSettingsPanel.Show(LobbyScreen.SavedLanValues(), true, values => {
			LobbyScreen.SaveLanValues(values);
			RefreshSummary();
		});
	}

	private void RefreshSummary() {
		matchSummary.text = MatchSettingsPanel.Summary(LobbyScreen.SavedLanValues());
	}

	private void Host() {
		if (!ApplyAddress()) return;
		Bots.RequestedBots = Bots.SavedLanCount;
		Bots.Level = Bots.SavedLevel;
		MatchRules.BeginSession(MatchRules.SavedMode);
		MatchRules.QuickMatchSeconds = MatchRules.SavedQuickMatchSeconds;
		statusText.text = NetworkManager.Singleton.StartHost() ? string.Empty : Loc.T("Could not host. Is the port already in use?");
	}

	private void Join() {
		if (!ApplyAddress()) return;
		statusText.text = Loc.T(NetworkManager.Singleton.StartClient() ? "Connecting..." : "Could not start the connection.");
	}

	private void Leave() {
		SessionExit.Leave();
	}

	// The first usable IPv4 address of this device, so the host can tell the other player what to type.
	// A PC often has several adapters (virtual ones for VPNs and emulators, or one with no network that gives
	// itself a 169.254.x.x address). Taking the first one showed players an address nobody could reach, so each
	// candidate is scored: an adapter with a default gateway (the real network) first, then home and office
	// ranges, then Wi-Fi or Ethernet. Link-local 169.254.x.x addresses are never used.
	public static string LocalIpAddress() {
		string best = null;
		int bestScore = -1;
		try {
			foreach (NetworkInterface network in NetworkInterface.GetAllNetworkInterfaces()) {
				if (network.OperationalStatus != OperationalStatus.Up) continue;
				if (network.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

				IPInterfaceProperties properties = network.GetIPProperties();
				bool hasGateway = HasIPv4Gateway(properties);
				bool physical = network.NetworkInterfaceType == NetworkInterfaceType.Wireless80211
					|| network.NetworkInterfaceType == NetworkInterfaceType.Ethernet;

				foreach (UnicastIPAddressInformation address in properties.UnicastAddresses) {
					if (address.Address.AddressFamily != AddressFamily.InterNetwork) continue;
					if (IPAddress.IsLoopback(address.Address)) continue;
					byte[] bytes = address.Address.GetAddressBytes();
					if (bytes[0] == 169 && bytes[1] == 254) continue; // link-local: no network behind it

					int score = (hasGateway ? 4 : 0) + (IsPrivate(bytes) ? 2 : 0) + (physical ? 1 : 0);
					if (score > bestScore) {
						bestScore = score;
						best = address.Address.ToString();
					}
				}
			}
		} catch (System.Exception) {
			// Some platforms do not allow listing network interfaces.
		}
		return best ?? "unknown";
	}

	private static bool HasIPv4Gateway(IPInterfaceProperties properties) {
		try {
			foreach (GatewayIPAddressInformation gateway in properties.GatewayAddresses) {
				if (gateway.Address.AddressFamily == AddressFamily.InterNetwork && !gateway.Address.Equals(IPAddress.Any)) return true;
			}
		} catch (System.Exception) {
			// Not every platform reports gateways (Android may not); the other hints still apply.
		}
		return false;
	}

	// 10.x.x.x, 172.16-31.x.x and 192.168.x.x: the ranges home and office Wi-Fi use.
	private static bool IsPrivate(byte[] ip) {
		return ip[0] == 10 || (ip[0] == 172 && ip[1] >= 16 && ip[1] <= 31) || (ip[0] == 192 && ip[1] == 168);
	}
}
