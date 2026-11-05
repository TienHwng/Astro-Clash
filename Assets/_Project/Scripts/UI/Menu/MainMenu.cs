using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Title screen shown when the game starts: pixel-art logo over a drifting starfield, the pilot name and rank in the
// corner, then PLAY (with a daily XP bonus tag) / PRACTICE / TUTORIAL / SETTINGS.
// It sits on top of the lobby scene; PLAY simply reveals the lobby underneath, PRACTICE starts a match with bots.
public class MainMenu : MonoBehaviour {
	private const int SortingOrder = 200;
	private const float FadeSeconds = 0.25f;
	private const float ColumnWidth = 660f;
	private const float RowGap = 20f;
	private const float HalfWidth = (ColumnWidth - RowGap) / 2f;

	private static MainMenu instance;
	private static bool shownThisSession;

	public static bool IsOpen => instance != null && instance.root.activeSelf;

	// Raised when the player leaves the title screen with PLAY.
	public static event Action Closed;

	private GameObject root;
	private CanvasGroup group;
	private RectTransform title;
	private TMP_InputField nameInput;
	private GameObject welcome;
	private TMP_InputField welcomeName;
	private float fadeDirection;
	private PilotRankCard career;
	private RectTransform dailyRibbon;
	private Image dailyText;

	// Set when PRACTICE starts, so leaving that match comes back to the title screen instead of the lobby.
	public static bool ShowOnNextVisit { get; set; }

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		shownThisSession = false;
		ShowOnNextVisit = false;
	}

	// Shows the title screen the first time the lobby scene opens in this run of the game (and after practice).
	public static void ShowOnFirstVisit() {
		if (ShowOnNextVisit) {
			ShowOnNextVisit = false;
			Show();
			return;
		}
		if (shownThisSession) return;
		shownThisSession = true;
		Show();
	}

	public static void Show() {
		if (instance == null) instance = new GameObject("MainMenu").AddComponent<MainMenu>();
		instance.root.SetActive(true);
		instance.group.alpha = 1f;
		instance.group.blocksRaycasts = true;
		instance.fadeDirection = 0f;
		instance.RefreshCareer();
		// First time on this device: ask for a name and suggest a practice match.
		if (!PlayerProfile.HasSavedName) instance.OpenWelcome();
	}

	private void Awake() {
		Build();
		BackButton.Register(this, SortingOrder, () => welcome.activeSelf, () => CloseWelcome(false));
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private void Update() {
		// Follow the profile (it picks its name a moment after the menu is built), unless the player is typing.
		PlayerProfile profile = PlayerProfile.Instance;
		if (profile != null && !nameInput.isFocused && nameInput.text != profile.PlayerName) {
			nameInput.SetTextWithoutNotify(profile.PlayerName);
		}

		// Gentle bob on the logo.
		if (title != null) title.anchoredPosition = new Vector2(0f, 250f + Mathf.Sin(Time.unscaledTime * 1.6f) * 8f);
		// The daily bonus ribbon breathes so the eye finds it.
		if (dailyRibbon != null && dailyRibbon.gameObject.activeSelf) {
			dailyRibbon.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.unscaledTime * 4f));
		}

		if (fadeDirection < 0f) {
			group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.unscaledDeltaTime / FadeSeconds);
			if (group.alpha <= 0f) {
				fadeDirection = 0f;
				root.SetActive(false);
			}
		}
	}

	// Rank strip and daily ribbon show the career as it is now (a match may have just added XP).
	private void RefreshCareer() {
		career.ShowCurrent();
		bool bonus = PilotCareer.DailyBonusReady;
		dailyRibbon.gameObject.SetActive(bonus);
		if (!bonus) return;
		string text = Loc.F("+{0} XP TODAY", PilotCareer.DailyBonusXp);
		PixelUI.SetPixelText(dailyText, text, 4f, PixelUI.Text, PixelUI.Yellow);
		Vector2 size = dailyText.rectTransform.sizeDelta + new Vector2(36f, 24f);
		dailyRibbon.sizeDelta = size;
		dailyText.rectTransform.anchoredPosition = new Vector2(0f, PixelUI.AccentShift(text, 4f));
	}

	private void Play() {
		group.blocksRaycasts = false;
		fadeDirection = -1f;
		Closed?.Invoke();
	}

	private void Practice() {
		Play();
		LobbyScreen.StartPractice();
	}

	private void OpenWelcome() {
		string current = PlayerProfile.Instance != null ? PlayerProfile.Instance.PlayerName : string.Empty;
		welcomeName.SetTextWithoutNotify(current);
		welcome.SetActive(true);
	}

	private void CloseWelcome(bool practice) {
		PlayerProfile profile = PlayerProfile.Instance;
		if (profile != null) {
			string name = PlayerProfile.CleanName(welcomeName.text);
			// Saving even the suggested name marks the welcome as done.
			profile.SetPlayerName(name.Length > 0 ? name : profile.PlayerName);
			nameInput.SetTextWithoutNotify(profile.PlayerName);
		}
		welcome.SetActive(false);
		if (practice) Practice();
	}

	private void BuildWelcome(Transform canvas) {
		RectTransform root = PixelUI.NewRect(canvas, "Welcome");
		PixelUI.Stretch(root);
		PixelUI.Fill(root, "Dim", PixelUI.Dim);
		welcome = root.gameObject;

		RectTransform window = PixelUI.Window(root, "WelcomeWindow", "WELCOME, PILOT!", new Vector2(1060f, 640f), PixelUI.Yellow);

		TextMeshProUGUI ask = PixelUI.Label(window, "What should we call you?", 34f, PixelUI.Text, TextAlignmentOptions.Center);
		PixelUI.Place(ask.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(960f, 50f));

		welcomeName = PixelUI.InputField(window, new Vector2(620f, 90f), "Your name", string.Empty, PlayerProfile.MaxNameLength);
		PixelUI.Place((RectTransform)welcomeName.transform, new Vector2(0.5f, 1f), new Vector2(0f, -200f), new Vector2(620f, 90f));

		TextMeshProUGUI tip = PixelUI.Label(window, "New here? A practice match against 3 bots is the best way to learn.", 28f, PixelUI.Muted,
			TextAlignmentOptions.Center);
		PixelUI.Place(tip.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -330f), new Vector2(960f, 80f));

		PixelButton practice = PixelUI.Button(window, "PRACTICE FIRST", new Vector2(500f, 100f), PixelUI.Orange, () => CloseWelcome(true), 5f);
		PixelUI.Place(practice.Rect, new Vector2(0.5f, 0f), new Vector2(-230f, 40f), new Vector2(500f, 100f));
		PixelButton later = PixelUI.Button(window, "LATER", new Vector2(320f, 100f), PixelUI.PanelLight, () => CloseWelcome(false), 5f);
		PixelUI.Place(later.Rect, new Vector2(0.5f, 0f), new Vector2(290f, 40f), new Vector2(320f, 100f));

		welcome.SetActive(false);
	}

	private void CommitName(string value) {
		PlayerProfile profile = PlayerProfile.Instance;
		if (profile == null) return;
		string name = PlayerProfile.CleanName(value);
		if (name.Length > 0 && name != profile.PlayerName) profile.SetPlayerName(name);
		nameInput.SetTextWithoutNotify(profile.PlayerName);
	}

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "MainMenuCanvas", SortingOrder);
		Transform canvas = screen.parent;
		root = canvas.gameObject;
		group = root.AddComponent<CanvasGroup>();

		// Background: two starfield layers moving at different speeds, plus a few ships drifting by.
		PixelUI.Starfield(canvas, 7, 3f, new Vector2(0.004f, 0.001f), true).transform.SetAsFirstSibling();
		RawImage near = PixelUI.Starfield(canvas, 21, 6f, new Vector2(0.012f, 0.003f), false);
		near.transform.SetSiblingIndex(1);

		RectTransform drifters = PixelUI.NewRect(canvas, "Drifters");
		PixelUI.Stretch(drifters);
		drifters.SetSiblingIndex(2);
		for (int i = 0; i < Mathf.Min(6, ShipSkins.Count); i++) {
			Image ship = PixelUI.NewRect(drifters, $"Ship{i}").gameObject.AddComponent<Image>();
			ship.sprite = ShipSkins.Get(i);
			ship.preserveAspect = true;
			ship.raycastTarget = false;
			ship.color = new Color(1f, 1f, 1f, 0.55f);
			MenuDrifter drifter = ship.gameObject.AddComponent<MenuDrifter>();
			drifter.Begin(i);
		}

		// Logo
		title = PixelUI.NewRect(screen, "Title");
		PixelUI.Place(title, new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(1200f, 420f));
		title.pivot = new Vector2(0.5f, 0.5f);

		Image astro = PixelUI.PixelText(title, "ASTRO", 17f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(astro.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 105f), astro.rectTransform.sizeDelta);
		astro.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		Image clash = PixelUI.PixelText(title, "CLASH", 17f, PixelUI.Orange, PixelUI.Red);
		PixelUI.Place(clash.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -65f), clash.rectTransform.sizeDelta);
		clash.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		Image subtitle = PixelUI.PixelText(title, "RECOIL ARENA", 6f, PixelUI.Cyan, Color.Lerp(PixelUI.Cyan, Color.white, 0.4f));
		PixelUI.Place(subtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -190f), subtitle.rectTransform.sizeDelta);
		subtitle.rectTransform.pivot = new Vector2(0.5f, 0.5f);

		// Pilot name, top-left. Shown above ships and in the kill feed; Vietnamese letters are fine.
		Image nameLabel = PixelUI.PixelText(screen, "PILOT", 4f, PixelUI.Muted);
		PixelUI.Place(nameLabel.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -40f), nameLabel.rectTransform.sizeDelta);
		string currentName = PlayerProfile.Instance != null ? PlayerProfile.Instance.PlayerName : string.Empty;
		nameInput = PixelUI.InputField(screen, new Vector2(460f, 80f), "Your name", currentName, PlayerProfile.MaxNameLength);
		PixelUI.Place((RectTransform)nameInput.transform, new Vector2(0f, 1f), new Vector2(40f, -90f), new Vector2(460f, 80f));
		nameInput.onEndEdit.AddListener(CommitName);

		// Pilot rank under the name: badge, rank, XP bar. Every finished match moves it.
		career = PilotRankCard.BuildCompact(screen, new Vector2(40f, -190f), 460f);

		// Buttons
		PixelButton play = PixelUI.Button(screen, "PLAY", new Vector2(ColumnWidth, 110f), PixelUI.Green, Play, 8f);
		PixelUI.Place(play.Rect, new Vector2(0.5f, 0.5f), new Vector2(0f, -95f), new Vector2(ColumnWidth, 110f));
		play.Rect.pivot = new Vector2(0.5f, 0.5f);

		PixelButton practice = PixelUI.Button(screen, "PRACTICE", new Vector2(ColumnWidth, 88f), PixelUI.Orange, Practice, 6f);
		PixelUI.Place(practice.Rect, new Vector2(0.5f, 0.5f), new Vector2(0f, -210f), new Vector2(ColumnWidth, 88f));
		practice.Rect.pivot = new Vector2(0.5f, 0.5f);

		// TUTORIAL and SETTINGS share a row. Each half is wide enough for "HƯỚNG DẪN" at full size; narrower,
		// the button shrank the label to fit.
		PixelButton tutorial = PixelUI.Button(screen, "TUTORIAL", new Vector2(HalfWidth, 88f), PixelUI.Purple, TutorialPanel.Show, 5f);
		PixelUI.Place(tutorial.Rect, new Vector2(0.5f, 0.5f), new Vector2(-(HalfWidth + RowGap) / 2f, -310f), new Vector2(HalfWidth, 88f));
		tutorial.Rect.pivot = new Vector2(0.5f, 0.5f);

		PixelButton settings = PixelUI.Button(screen, "SETTINGS", new Vector2(HalfWidth, 88f), PixelUI.Blue, SettingsPanel.Show, 5f);
		PixelUI.Place(settings.Rect, new Vector2(0.5f, 0.5f), new Vector2((HalfWidth + RowGap) / 2f, -310f), new Vector2(HalfWidth, 88f));
		settings.Rect.pivot = new Vector2(0.5f, 0.5f);

		// A red tag with light letters (the pixel font has a dark outline, so dark letters would blur) on PLAY's top-right corner while today's first-match bonus is still waiting.
		Image ribbon = PixelUI.Frame(screen, "DailyBonus", PixelUI.Red, PixelUI.Yellow);
		ribbon.raycastTarget = false;
		dailyRibbon = ribbon.rectTransform;
		PixelUI.Place(dailyRibbon, new Vector2(0.5f, 0.5f), new Vector2(ColumnWidth / 2f - 30f, -95f + 55f), new Vector2(300f, 60f));
		dailyRibbon.pivot = new Vector2(0.5f, 0.5f);
		dailyRibbon.localEulerAngles = new Vector3(0f, 0f, 6f);
		dailyText = PixelUI.PixelText(dailyRibbon, "+100 XP TODAY", 4f, PixelUI.Text, PixelUI.Yellow);
		PixelUI.Place(dailyText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, dailyText.rectTransform.sizeDelta);

		BuildWelcome(canvas);

		TextMeshProUGUI footer = PixelUI.Label(screen, $"v{Application.version}  -  Mobile Application Development", 24f, PixelUI.Muted,
			TextAlignmentOptions.BottomRight);
		PixelUI.Place(footer.rectTransform, new Vector2(1f, 0f), new Vector2(-30f, 20f), new Vector2(900f, 40f));
	}

}

// A ship sprite that floats across the title screen and wraps around the edges.
public class MenuDrifter : MonoBehaviour {
	private RectTransform rect;
	private RectTransform area;
	private Vector2 velocity;
	private float spin;

	public void Begin(int index) {
		rect = (RectTransform)transform;
		area = (RectTransform)transform.parent;

		System.Random random = new System.Random(index * 7919 + 13);
		float size = 90f + random.Next(80);
		rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = new Vector2(size, size);
		rect.anchoredPosition = new Vector2(random.Next(-900, 900), random.Next(-480, 480));

		float angle = (float)(random.NextDouble() * Mathf.PI * 2f);
		float speed = 30f + random.Next(50);
		velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
		spin = (float)(random.NextDouble() * 2.0 - 1.0) * 6f;
		rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg - 90f);
	}

	private void Update() {
		if (rect == null) return;

		rect.anchoredPosition += velocity * Time.unscaledDeltaTime;
		rect.Rotate(0f, 0f, spin * Time.unscaledDeltaTime);

		// Wrap once the ship is fully off one side.
		Vector2 half = area.rect.size / 2f + rect.sizeDelta;
		Vector2 position = rect.anchoredPosition;
		if (position.x > half.x) position.x = -half.x;
		else if (position.x < -half.x) position.x = half.x;
		if (position.y > half.y) position.y = -half.y;
		else if (position.y < -half.y) position.y = half.y;
		rect.anchoredPosition = position;
	}
}
