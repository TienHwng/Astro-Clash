using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Settings window in two columns. Left: master, music and sound volume, frame-rate cap (30 / 60 / 120), vibration.
// Right: language, on-screen button size, which hand holds the joystick, aim assist, and bringing back the control guide.
// Opened from the main menu, the lobby and the in-match menu.
public class SettingsPanel : MonoBehaviour {
	private const int SortingOrder = 300;
	// Sized for the longest labels: "HƯỚNG DẪN" (232 wide) and "TIẾNG VIỆT" on a two-choice button.
	private const float ColumnWidth = 800f;
	private const float LabelWidth = 270f;
	private const float ChoiceGap = 10f;
	private static readonly float[] RowY = { 250f, 140f, 30f, -80f, -190f };

	private static SettingsPanel instance;

	private Slider masterSlider;
	private Image masterValue;
	private Slider musicSlider;
	private Image musicValue;
	private Slider sfxSlider;
	private Image sfxValue;
	private PixelButton[] frameRateButtons;
	private PixelButton vibrationOn;
	private PixelButton vibrationOff;
	private PixelButton aimAssistOn;
	private PixelButton aimAssistOff;

	private PixelButton english;
	private PixelButton vietnamese;
	private Slider sizeSlider;
	private Image sizeValue;
	private PixelButton rightHand;
	private PixelButton leftHand;
	private PixelButton hintsButton;
	private TextMeshProUGUI note;

	public static void Show() {
		if (instance == null) instance = new GameObject("SettingsPanel").AddComponent<SettingsPanel>();
		instance.gameObject.SetActive(true);
		instance.note.gameObject.SetActive(false);
		instance.Refresh();
	}

	private void Awake() {
		Build();
		BackButton.Register(this, SortingOrder, () => gameObject.activeSelf, () => gameObject.SetActive(false));
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "SettingsCanvas", SortingOrder);
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();

		RectTransform window = PixelUI.Window(screen, "SettingsWindow", "SETTINGS", new Vector2(2f * ColumnWidth + 80f, 900f), PixelUI.Cyan);
		const float left = -ColumnWidth / 2f - 20f;
		const float right = ColumnWidth / 2f + 20f;

		// ---- Left column: sound, frame rate, vibration
		masterSlider = AddSliderRow(window, left, RowY[0], "MASTER", out masterValue, value => {
			GameSettings.MasterVolume = value;
			ShowPercent(masterValue, value);
		});
		musicSlider = AddSliderRow(window, left, RowY[1], "MUSIC", out musicValue, value => {
			GameSettings.MusicVolume = value;
			ShowPercent(musicValue, value);
		});
		sfxSlider = AddSliderRow(window, left, RowY[2], "SOUND FX", out sfxValue, value => {
			GameSettings.SfxVolume = value;
			ShowPercent(sfxValue, value);
		});

		AddLabel(window, left, RowY[3], "FPS");
		frameRateButtons = new PixelButton[GameSettings.FrameRateOptions.Length];
		for (int i = 0; i < frameRateButtons.Length; i++) {
			int frameRate = GameSettings.FrameRateOptions[i];
			frameRateButtons[i] = AddChoice(window, left, RowY[3], i, frameRateButtons.Length, frameRate.ToString(), () => {
				GameSettings.FrameRate = frameRate;
				Refresh();
			});
		}

		AddLabel(window, left, RowY[4], "VIBRATE");
		vibrationOn = AddChoice(window, left, RowY[4], 0, 2, "ON", () => SetVibration(true));
		vibrationOff = AddChoice(window, left, RowY[4], 1, 2, "OFF", () => SetVibration(false));

		// ---- Right column: language, controls, aim help, guide
		AddLabel(window, right, RowY[0], "LANGUAGE");
		english = AddChoice(window, right, RowY[0], 0, 2, "ENGLISH", () => SetLanguage(GameLanguage.English));
		vietnamese = AddChoice(window, right, RowY[0], 1, 2, "TIẾNG VIỆT", () => SetLanguage(GameLanguage.Vietnamese));

		sizeSlider = AddSliderRow(window, right, RowY[1], "BUTTONS", out sizeValue, value => {
			GameSettings.ControlScale = value;
			ShowPercent(sizeValue, GameSettings.ControlScale);
		}, GameSettings.MinControlScale, GameSettings.MaxControlScale);

		AddLabel(window, right, RowY[2], "HAND");
		rightHand = AddChoice(window, right, RowY[2], 0, 2, "RIGHT", () => SetLeftHanded(false));
		leftHand = AddChoice(window, right, RowY[2], 1, 2, "LEFT", () => SetLeftHanded(true));

		AddLabel(window, right, RowY[3], "AIM HELP");
		aimAssistOn = AddChoice(window, right, RowY[3], 0, 2, "ON", () => SetAimAssist(true));
		aimAssistOff = AddChoice(window, right, RowY[3], 1, 2, "OFF", () => SetAimAssist(false));

		AddLabel(window, right, RowY[4], "GUIDE");
		hintsButton = AddChoice(window, right, RowY[4], 0, 1, "SHOW CONTROL HINTS", () => {
			// In a match it marks the real controls; in the menus it shows over a set of sample controls.
			// Settings steps aside while the guide is up and comes back when it closes, so the player
			// returns to where they opened the guide from.
			ControlHintOverlay.ResetShown();
			FlightSchool.ResetProgress(); // the in-match checklist starts again too
			gameObject.SetActive(false);
			if (!MobileControls.ShowControlHintsNow(Show)) MobileControls.ShowControlHintsPreview(Show);
		});
		hintsButton.SetFill(PixelUI.Purple);

		note = PixelUI.Label(window, string.Empty, 26f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(note.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(1400f, 40f));
		note.rectTransform.pivot = new Vector2(0.5f, 0f);
		note.gameObject.SetActive(false);

		PixelButton close = PixelUI.Button(window, "CLOSE", new Vector2(300f, 90f), PixelUI.Blue, () => gameObject.SetActive(false), 5f);
		PixelUI.Place(close.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(300f, 90f));
		close.Rect.pivot = new Vector2(0.5f, 0f);
	}

	// ---- Rows -------------------------------------------------------------------------------------------------

	private static void AddLabel(RectTransform window, float columnX, float y, string text) {
		Image label = PixelUI.PixelText(window, text, 4f, PixelUI.Text);
		PixelUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(columnX - ColumnWidth / 2f + 20f, y), label.rectTransform.sizeDelta);
		label.rectTransform.pivot = new Vector2(0f, 0.5f);
	}

	// One of `count` equal buttons filling the space right of the label.
	private static PixelButton AddChoice(RectTransform window, float columnX, float y, int index, int count, string text, Action onClick) {
		float areaLeft = columnX - ColumnWidth / 2f + LabelWidth;
		float areaWidth = ColumnWidth - LabelWidth - 20f;
		float width = (areaWidth - ChoiceGap * (count - 1)) / count;
		float x = areaLeft + index * (width + ChoiceGap) + width / 2f;

		PixelButton button = PixelUI.Button(window, text, new Vector2(width, 80f), PixelUI.PanelLight, () => onClick(), 4f);
		PixelUI.Place(button.Rect, new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(width, 80f));
		return button;
	}

	// The range is set before the slider reports changes: setting a minimum above the starting value of 0 moves
	// the value, and a listener already attached would save that as the player's choice (this kept button size at 80%).
	private static Slider AddSliderRow(RectTransform window, float columnX, float y, string text, out Image value, Action<float> onChange,
		float min = 0f, float max = 1f) {
		AddLabel(window, columnX, y, text);
		float areaLeft = columnX - ColumnWidth / 2f + LabelWidth;
		const float valueWidth = 120f;
		float sliderWidth = ColumnWidth - LabelWidth - 20f - valueWidth - 16f;

		Slider slider = PixelUI.Slider(window, new Vector2(sliderWidth, 60f), PixelUI.Cyan);
		RectTransform rect = (RectTransform)slider.transform;
		PixelUI.Place(rect, new Vector2(0.5f, 0.5f), new Vector2(areaLeft + sliderWidth / 2f, y), new Vector2(sliderWidth, 60f));
		slider.minValue = min;
		slider.maxValue = max;
		slider.onValueChanged.AddListener(v => onChange(v));

		value = PixelUI.PixelText(window, "100%", 4f, PixelUI.Yellow);
		PixelUI.Place(value.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(columnX + ColumnWidth / 2f - 20f, y), value.rectTransform.sizeDelta);
		value.rectTransform.pivot = new Vector2(1f, 0.5f);
		return slider;
	}

	// ---- Actions ----------------------------------------------------------------------------------------------

	private void SetVibration(bool on) {
		GameSettings.Vibration = on;
		Refresh();
		if (on) Haptics.Play(Haptics.Strength.Medium); // a sample
	}

	private void SetAimAssist(bool on) {
		GameSettings.AimAssist = on;
		Refresh();
	}

	private void SetLeftHanded(bool left) {
		GameSettings.LeftHanded = left;
		Refresh();
	}

	// Menus are built once, so the menu screens are rebuilt to show the new language. In a match the
	// change shows from the next screen instead.
	private void SetLanguage(GameLanguage language) {
		if (GameSettings.Language == language) return;
		GameSettings.Language = language;

		NetworkManager nm = NetworkManager.Singleton;
		bool inSession = nm != null && nm.IsListening;
		if (!inSession && SceneManager.GetActiveScene().name == SceneName.LobbyScene.ToString()) {
			MainMenu.ShowOnNextVisit = true;
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			return;
		}
		note.text = Loc.T("The new language shows from the next screen.");
		note.gameObject.SetActive(true);
		Refresh();
	}

	private void Refresh() {
		masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
		ShowPercent(masterValue, GameSettings.MasterVolume);
		musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
		ShowPercent(musicValue, GameSettings.MusicVolume);
		sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
		ShowPercent(sfxValue, GameSettings.SfxVolume);
		sizeSlider.SetValueWithoutNotify(GameSettings.ControlScale);
		ShowPercent(sizeValue, GameSettings.ControlScale);

		for (int i = 0; i < frameRateButtons.Length; i++) {
			Select(frameRateButtons[i], GameSettings.FrameRateOptions[i] == GameSettings.FrameRate);
		}
		Select(vibrationOn, GameSettings.Vibration);
		Select(vibrationOff, !GameSettings.Vibration);
		Select(aimAssistOn, GameSettings.AimAssist);
		Select(aimAssistOff, !GameSettings.AimAssist);
		Select(english, GameSettings.Language == GameLanguage.English);
		Select(vietnamese, GameSettings.Language == GameLanguage.Vietnamese);
		Select(rightHand, !GameSettings.LeftHanded);
		Select(leftHand, GameSettings.LeftHanded);

	}

	private static void Select(PixelButton button, bool selected) {
		button.SetFill(selected ? PixelUI.Cyan : PixelUI.PanelLight);
	}

	private static void ShowPercent(Image label, float value) {
		PixelUI.SetPixelText(label, $"{Mathf.RoundToInt(value * 100f)}%", 4f, PixelUI.Yellow, PixelUI.Yellow);
	}
}
