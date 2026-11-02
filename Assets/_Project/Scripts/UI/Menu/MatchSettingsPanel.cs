using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One window for every match option, with all choices visible at once instead of buttons that cycle:
// two mode cards (with what each mode means), the Quick Match length, the number of bots and their level.
// Used by the lobby room (synced to everyone through the lobby) and by the LAN windows (saved on this device).
public class MatchSettingsPanel : MonoBehaviour {
	private const int SortingOrder = 270;

	public struct Values {
		public MatchMode mode;
		public int seconds;
		public int bots;
		public BotLevel level;
		public int maxBots;
	}

	// One line for a lobby or LAN window, e.g. "Quick Match 90s  -  2 hard bots".
	public static string Summary(Values values) {
		string mode = values.mode == MatchMode.Classic ? Loc.F("Classic, first to {0}", MatchRules.TargetScore) : Loc.F("Quick Match {0}s", values.seconds);
		string level = Loc.T(Bots.LevelLabel(values.level)).ToLowerInvariant();
		string bots = values.bots == 0 ? Loc.T("no bots") : Loc.F(values.bots > 1 ? "{0} {1} bots" : "{0} {1} bot", values.bots, level);
		return $"{mode}  -  {bots}";
	}

	private static MatchSettingsPanel instance;

	private GameObject window;
	private Values values;
	private bool editable;
	private Action<Values> changed;

	private Image quickMatchCard;
	private Image classicCard;
	private PixelButton[] timeButtons;
	private TextMeshProUGUI classicNote;
	private Image botCount;
	private PixelButton botMinus;
	private PixelButton botPlus;
	private PixelButton[] levelButtons;
	private TextMeshProUGUI hostNote;
	private RectTransform timeRow;

	// Opens the window. `changed` runs after every change with the new values (never when not editable).
	public static void Show(Values current, bool canEdit, Action<Values> onChanged) {
		if (instance == null) instance = new GameObject("MatchSettingsPanel").AddComponent<MatchSettingsPanel>();
		instance.values = current;
		instance.editable = canEdit;
		instance.changed = onChanged;
		instance.window.SetActive(true);
		instance.Refresh();
	}

	// Lets an open window follow changes made elsewhere (for example the host's lobby update arriving).
	public static void UpdateIfOpen(Values current) {
		if (instance == null || !instance.window.activeSelf) return;
		instance.values = current;
		instance.Refresh();
	}

	private void Awake() {
		RectTransform screen = PixelUI.CreateScreen(transform, "MatchSettingsCanvas", SortingOrder);
		window = screen.parent.gameObject;
		BackButton.Register(this, SortingOrder, () => window.activeSelf, () => window.SetActive(false));
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();

		RectTransform panel = PixelUI.Window(screen, "MatchSettingsWindow", "MATCH SETTINGS", new Vector2(1320f, 960f), PixelUI.Yellow);

		// Mode: two cards side by side.
		AddSectionLabel(panel, "MODE", -120f);
		quickMatchCard = AddModeCard(panel, MatchMode.QuickMatch, -330f, "QUICK MATCH", PixelUI.Blue,
			"Most kills when time runs out.\n3 health, respawn after 3 s.", ShipSkins.Get(ShipSkins.SelectedIndex));
		classicCard = AddModeCard(panel, MatchMode.Classic, 330f, "CLASSIC", PixelUI.Orange,
			Loc.F("Last pilot standing wins the round.\nFirst to {0} points wins. 1 hull + pilot.", MatchRules.TargetScore), PilotSprite.Get());

		// Time (Quick Match) or a note (Classic).
		AddSectionLabel(panel, "TIME", -430f);
		timeRow = PixelUI.NewRect(panel, "TimeRow");
		PixelUI.Place(timeRow, new Vector2(0.5f, 1f), new Vector2(60f, -410f), new Vector2(1000f, 84f));
		timeButtons = new PixelButton[MatchRules.QuickMatchTimes.Length];
		for (int i = 0; i < timeButtons.Length; i++) {
			int seconds = MatchRules.QuickMatchTimes[i];
			timeButtons[i] = AddChoice(timeRow, $"{seconds}S", i, timeButtons.Length, 210f, () => Change(v => { v.seconds = seconds; return v; }));
		}
		classicNote = PixelUI.Label(panel, "No clock: rounds go on until one pilot is left.", 30f, PixelUI.Muted, TextAlignmentOptions.Left);
		PixelUI.Place(classicNote.rectTransform, new Vector2(0.5f, 1f), new Vector2(60f, -430f), new Vector2(1000f, 44f));

		// Bots: how many, and how good.
		AddSectionLabel(panel, "BOTS", -560f);
		RectTransform botRow = PixelUI.NewRect(panel, "BotRow");
		PixelUI.Place(botRow, new Vector2(0.5f, 1f), new Vector2(60f, -540f), new Vector2(1000f, 84f));
		botMinus = PixelUI.Button(botRow, "-", new Vector2(90f, 84f), PixelUI.PanelLight, () => Change(v => { v.bots = Mathf.Max(0, v.bots - 1); return v; }), 6f);
		PixelUI.Place(botMinus.Rect, new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(90f, 84f));
		botCount = PixelUI.PixelText(botRow, "0", 6f, PixelUI.Yellow);
		PixelUI.Place(botCount.rectTransform, new Vector2(0f, 0.5f), new Vector2(110f, 0f), botCount.rectTransform.sizeDelta);
		botPlus = PixelUI.Button(botRow, "+", new Vector2(90f, 84f), PixelUI.PanelLight, () => Change(v => { v.bots = Mathf.Min(v.maxBots, v.bots + 1); return v; }), 6f);
		PixelUI.Place(botPlus.Rect, new Vector2(0f, 0.5f), new Vector2(190f, 0f), new Vector2(90f, 84f));

		RectTransform levelRow = PixelUI.NewRect(botRow, "LevelRow");
		PixelUI.Place(levelRow, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(680f, 84f));
		levelButtons = new PixelButton[3];
		for (int i = 0; i < levelButtons.Length; i++) {
			BotLevel level = (BotLevel)i;
			levelButtons[i] = AddChoice(levelRow, Bots.LevelLabel(level), i, 3, 210f, () => Change(v => { v.level = level; return v; }));
		}

		hostNote = PixelUI.Label(panel, "Only the host can change these.", 28f, PixelUI.Muted, TextAlignmentOptions.Center);
		PixelUI.Place(hostNote.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(1000f, 40f));

		PixelButton done = PixelUI.Button(panel, "DONE", new Vector2(300f, 90f), PixelUI.Green, () => window.SetActive(false), 5f);
		PixelUI.Place(done.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(300f, 90f));
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private static void AddSectionLabel(RectTransform parent, string text, float y) {
		Image label = PixelUI.PixelText(parent, text, 4f, PixelUI.Muted);
		PixelUI.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(50f, y), label.rectTransform.sizeDelta);
	}

	private Image AddModeCard(RectTransform parent, MatchMode mode, float x, string title, Color accent, string description, Sprite icon) {
		Image card = PixelUI.Frame(parent, title + "Card", PixelUI.PanelLight, PixelUI.Border);
		PixelUI.Place(card.rectTransform, new Vector2(0.5f, 1f), new Vector2(x, -160f), new Vector2(600f, 220f));
		card.rectTransform.pivot = new Vector2(0.5f, 1f);
		Button button = card.gameObject.AddComponent<Button>();
		button.transition = Selectable.Transition.None;
		PixelUI.DisableNavigation(button);
		button.onClick.AddListener(ScreenFx.Click);
		button.onClick.AddListener(() => Change(v => { v.mode = mode; return v; }));

		Image picture = PixelUI.NewRect(card.rectTransform, "Icon").gameObject.AddComponent<Image>();
		picture.sprite = icon;
		picture.preserveAspect = true;
		picture.raycastTarget = false;
		PixelUI.Place(picture.rectTransform, new Vector2(0f, 0.5f), new Vector2(30f, 0f), new Vector2(130f, 130f));

		Image name = PixelUI.PixelText(card.rectTransform, title, 5f, accent, Color.Lerp(accent, Color.white, 0.4f));
		PixelUI.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(185f, -30f), name.rectTransform.sizeDelta);

		TextMeshProUGUI text = PixelUI.Label(card.rectTransform, description, 26f, PixelUI.Text, TextAlignmentOptions.TopLeft);
		PixelUI.Place(text.rectTransform, new Vector2(0f, 1f), new Vector2(185f, -100f), new Vector2(390f, 100f));
		return card;
	}

	// A button in a row of `count` equal choices.
	private static PixelButton AddChoice(RectTransform row, string label, int index, int count, float width, Action onClick) {
		PixelButton button = PixelUI.Button(row, label, new Vector2(width, 84f), PixelUI.PanelLight, () => onClick(), 4f);
		float gap = 20f;
		float x = index * (width + gap);
		PixelUI.Place(button.Rect, new Vector2(0f, 0.5f), new Vector2(x, 0f), new Vector2(width, 84f));
		return button;
	}

	private void Change(Func<Values, Values> apply) {
		if (!editable) return;
		values = apply(values);
		values.bots = Mathf.Clamp(values.bots, 0, values.maxBots);
		Refresh();
		changed?.Invoke(values);
	}

	private void Refresh() {
		bool quickMatch = values.mode == MatchMode.QuickMatch;
		PixelUI.ApplyFrame(quickMatchCard, quickMatch ? Color.Lerp(PixelUI.PanelLight, PixelUI.Blue, 0.35f) : PixelUI.PanelLight,
			quickMatch ? PixelUI.Cyan : PixelUI.Border);
		PixelUI.ApplyFrame(classicCard, !quickMatch ? Color.Lerp(PixelUI.PanelLight, PixelUI.Orange, 0.3f) : PixelUI.PanelLight,
			!quickMatch ? PixelUI.Yellow : PixelUI.Border);

		timeRow.gameObject.SetActive(quickMatch);
		classicNote.gameObject.SetActive(!quickMatch);
		for (int i = 0; i < timeButtons.Length; i++) {
			bool selected = MatchRules.QuickMatchTimes[i] == values.seconds;
			timeButtons[i].SetFill(selected ? PixelUI.Cyan : PixelUI.PanelLight);
			timeButtons[i].SetInteractable(editable);
		}

		PixelUI.SetPixelText(botCount, values.bots.ToString(), 6f, PixelUI.Yellow, PixelUI.Yellow);
		botMinus.SetInteractable(editable && values.bots > 0);
		botPlus.SetInteractable(editable && values.bots < values.maxBots);
		for (int i = 0; i < levelButtons.Length; i++) {
			BotLevel level = (BotLevel)i;
			bool selected = level == values.level;
			levelButtons[i].SetFill(selected ? Bots.LevelColor(level) : PixelUI.PanelLight);
			levelButtons[i].SetInteractable(editable && values.bots > 0);
		}

		hostNote.gameObject.SetActive(!editable);
	}
}
