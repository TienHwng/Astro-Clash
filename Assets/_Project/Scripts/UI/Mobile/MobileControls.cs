using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// On-screen aim joystick (bottom-left) plus FIRE, DASH and POWER-UP buttons (bottom-right), shown on every platform.
// On PC the joystick can be dragged with the mouse or driven with WASD / arrow keys.
// Built in code so no scene changes are needed; MatchManager adds this component to itself.
// ShipInputHandler reads AimInput and the Consume...() methods while IsActive is true.
// MENU > CONTROLS LAYOUT lets the player drag every control to a new spot; positions are saved in PlayerPrefs.
public class MobileControls : MonoBehaviour {
	private const float JoystickSize = 320f;
	private const float KnobSize = 130f;
	private const float FireSize = 240f;
	private const float SmallButtonSize = 170f;
	private const float Margin = 80f;
	private const float ArrowSize = 36f;

	// Bumped when the default layout changes, so everyone starts from the new one.
	private const string LayoutPrefix = "MobileLayout.v2.";
	private static readonly Color EditTint = new Color(1f, 1f, 1f, 0.55f);

	public static bool IsActive { get; private set; }

	// While true the controls only move when dragged and do not fire, dash or aim.
	public static bool IsEditing { get; private set; }

	// Joystick direction in screen space (+y is up). Zero while the stick is released.
	public static Vector2 AimInput { get; internal set; }

	private static bool firePressed;
	private static bool dashPressed;
	private static bool dashReleased;
	private static bool powerUpPressed;

	private static bool dashDirectionRequested;
	private static ArcDashDirection requestedDashDirection;

	// True once per change of the dash direction made by dragging the DASH button.
	public static bool ConsumeDashDirection(out ArcDashDirection direction) {
		direction = requestedDashDirection;
		return Consume(ref dashDirectionRequested);
	}

	internal static void RequestDashDirection(ArcDashDirection direction) {
		requestedDashDirection = direction;
		dashDirectionRequested = true;
	}

	public static bool ConsumeFire() => Consume(ref firePressed);
	public static bool ConsumeDashPressed() => Consume(ref dashPressed);
	public static bool ConsumeDashReleased() => Consume(ref dashReleased);
	public static bool ConsumePowerUp() => Consume(ref powerUpPressed);

	private static bool Consume(ref bool flag) {
		bool value = flag;
		flag = false;
		return value;
	}

	internal static void Press(MobileButtonKind kind) {
		switch (kind) {
			case MobileButtonKind.Fire: firePressed = true; break;
			case MobileButtonKind.Dash: dashPressed = true; break;
			case MobileButtonKind.PowerUp: powerUpPressed = true; break;
		}
	}

	internal static void Release(MobileButtonKind kind) {
		if (kind == MobileButtonKind.Dash) dashReleased = true;
	}

	private class LayoutItem {
		public string key;
		public RectTransform rect;
		public Vector2 defaultPosition;
	}

	private readonly List<LayoutItem> layoutItems = new List<LayoutItem>();
	private GameObject layoutToggleButton;
	private GameObject layoutEditPanel;
	private RectTransform safeAreaRoot;
	private Image powerBackground;
	private Image powerIcon;
	private GameObject powerLabel;
	private Sprite[] powerBackgrounds;
	private PowerUpType? shownItem;
	private MobileJoystickPad joystickPad;
	private bool keyboardAiming;
	private Rect appliedSafeArea;
	private Vector2Int appliedScreenSize;

	private void Awake() {
		MatchHud.EnsureEventSystem();
		BuildUi();
		ApplySafeArea();
		GameSettings.Changed += ApplyControlSettings;
		BackButton.Register(this, 93, () => IsEditing && current == this, () => SetEditing(false));
	}

	private void OnDestroy() {
		GameSettings.Changed -= ApplyControlSettings;
	}

	private void OnEnable() {
		current = this;
		IsActive = true;
	}

	private void OnDisable() {
		if (current == this) current = null;
		IsActive = false;
		IsEditing = false;
		AimInput = Vector2.zero;
		firePressed = dashPressed = dashReleased = powerUpPressed = dashDirectionRequested = false;
	}

	// A clicked button stays "selected", and the next Enter press (the fire key) would click it again.
	// Drop the selection every frame, except while the player is typing in an input field.
	private static void ClearUiSelection() {
		EventSystem eventSystem = EventSystem.current;
		if (eventSystem == null) return;

		GameObject selected = eventSystem.currentSelectedGameObject;
		if (selected == null || selected.GetComponent<TMP_InputField>() != null) return;

		eventSystem.SetSelectedGameObject(null);
	}

	private void Update() {
		ClearUiSelection();
		UpdateKeyboardAim();
		UpdatePowerButton();

		if (appliedSafeArea != Screen.safeArea || appliedScreenSize.x != Screen.width || appliedScreenSize.y != Screen.height) {
			ApplySafeArea();
		}
	}

	// Presses made while there is no ship (waiting to respawn, spectating) used to wait here and fire on the
	// new ship's first frame: a DASH tapped while dead started an orbit the moment the ship came back.
	// At the end of every frame without a ship, nobody is going to read them, so drop them.
	private void LateUpdate() {
		NetworkManager nm = NetworkManager.Singleton;
		bool hasShip = nm != null && nm.IsListening && nm.LocalClient != null && nm.LocalClient.PlayerObject != null;
		if (!hasShip) firePressed = dashPressed = dashReleased = powerUpPressed = dashDirectionRequested = false;
	}

	// WASD / arrow keys push the joystick like a finger would. A finger or mouse drag on the pad wins.
	private void UpdateKeyboardAim() {
		Keyboard keyboard = Keyboard.current;
		if (keyboard == null || joystickPad == null || joystickPad.IsHeld || IsEditing) return;

		Vector2 direction = Vector2.zero;
		if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.y += 1f;
		if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.y -= 1f;
		if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
		if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;

		if (direction != Vector2.zero) {
			direction.Normalize();
			AimInput = direction;
			joystickPad.knob.anchoredPosition = direction * joystickPad.travel;
			keyboardAiming = true;
		} else if (keyboardAiming) {
			AimInput = Vector2.zero;
			joystickPad.knob.anchoredPosition = Vector2.zero;
			keyboardAiming = false;
		}
	}

	// Keep the controls out of notches and rounded corners.
	private void ApplySafeArea() {
		appliedSafeArea = Screen.safeArea;
		appliedScreenSize = new Vector2Int(Screen.width, Screen.height);
		if (Screen.width <= 0 || Screen.height <= 0) return;

		Vector2 min = appliedSafeArea.position;
		Vector2 max = appliedSafeArea.position + appliedSafeArea.size;
		safeAreaRoot.anchorMin = new Vector2(min.x / Screen.width, min.y / Screen.height);
		safeAreaRoot.anchorMax = new Vector2(max.x / Screen.width, max.y / Screen.height);
		safeAreaRoot.offsetMin = safeAreaRoot.offsetMax = Vector2.zero;
	}

	private void BuildUi() {
		GameObject canvasGo = new GameObject("MobileControlsCanvas");
		canvasGo.transform.SetParent(transform, false);

		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		// Below MatchHud (100) so the result screen covers the controls; a menu preview sits above the menus.
		canvas.sortingOrder = buildingPreview ? PreviewSortingOrder : 90;

		CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		canvasGo.AddComponent<AdaptiveScaler>();
		canvasGo.AddComponent<GraphicRaycaster>();

		GameObject safeGo = new GameObject("SafeArea", typeof(RectTransform));
		safeGo.transform.SetParent(canvasGo.transform, false);
		safeAreaRoot = (RectTransform)safeGo.transform;

		// Joystick
		GameObject baseGo = new GameObject("AimJoystick", typeof(RectTransform), typeof(Image), typeof(MobileJoystickPad));
		baseGo.transform.SetParent(safeAreaRoot, false);
		RectTransform baseRect = (RectTransform)baseGo.transform;
		baseRect.anchorMin = baseRect.anchorMax = Vector2.zero;
		baseRect.pivot = new Vector2(0.5f, 0.5f);
		baseRect.sizeDelta = new Vector2(JoystickSize, JoystickSize);
		baseRect.anchoredPosition = new Vector2(Margin + JoystickSize / 2f, Margin + JoystickSize / 2f);
		RegisterLayoutItem("Aim", baseRect);
		Image baseImage = baseGo.GetComponent<Image>();
		baseImage.sprite = CreateCircleSprite(new Color(0.09f, 0.13f, 0.24f, 0.75f), PixelUI.Border, JoystickSize, true);

		GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
		knobGo.transform.SetParent(baseRect, false);
		RectTransform knobRect = (RectTransform)knobGo.transform;
		knobRect.sizeDelta = new Vector2(KnobSize, KnobSize);
		Image knobImage = knobGo.GetComponent<Image>();
		knobImage.sprite = CreateCircleSprite(new Color32(0x3c, 0x5a, 0x8c, 240), PixelUI.Cyan, KnobSize, false);
		knobImage.raycastTarget = false;

		MobileJoystickPad pad = baseGo.GetComponent<MobileJoystickPad>();
		pad.knob = knobRect;
		pad.travel = JoystickSize / 2f - KnobSize / 2f;
		joystickPad = pad;

		// Action buttons: FIRE, the one pressed all the time, sits right under the thumb in the corner;
		// DASH above and POWER below sit to its left.
		bool showKeyHints = !Application.isMobilePlatform;
		CreateButton(MobileButtonKind.Fire, "FIRE", showKeyHints ? "ENTER" : null, FireSize, new Vector2(-200f, 210f),
			new Color32(0x1f, 0x7f, 0x9c, 235), 7f);
		CreateButton(MobileButtonKind.Dash, "DASH", showKeyHints ? "SPACE" : null, SmallButtonSize, new Vector2(-440f, 370f),
			new Color32(0xc0, 0x72, 0x1c, 235), 4f);
		CreateButton(MobileButtonKind.PowerUp, "POWER", showKeyHints ? "'" : null, SmallButtonSize, new Vector2(-460f, 145f),
			new Color32(0x6a, 0x44, 0xb8, 235), 4f);

		BuildPowerButtonDisplay(showKeyHints);
		Transform fire = safeAreaRoot.Find("FIREButton");
		if (fire != null) fire.gameObject.AddComponent<FireAmmoRing>();

		LoadLayout();
		ApplyControlSettings();
		BuildLayoutEditor();
		joystickRect = baseRect;
		if (!buildingPreview) AttachControlHints(baseRect);
	}

	private static MobileControls current;
	private RectTransform joystickRect;

	// MENU > CONTROLS LAYOUT. (There is no button for it on the play screen, where it was easy to hit by mistake.)
	public static void BeginLayoutEdit() {
		if (current != null) current.SetEditing(true);
	}

	// Settings: show the control guide right away when a match is on screen. Returns false when there is none.
	public static bool ShowControlHintsNow() {
		if (current == null || current.GetComponent<ControlHintOverlay>() != null) return current != null;
		current.AttachControlHints(current.joystickRect);
		return true;
	}

	// First match only: a dimmed guide pointing at each control.
	// Settings > GUIDE from a menu: sample controls with the guide over them, removed when the guide closes.
	private const int PreviewSortingOrder = 280; // above the title screen (200), below Settings (300)
	private static bool buildingPreview;

	public static void ShowControlHintsPreview() {
		buildingPreview = true;
		GameObject go = new GameObject("ControlsPreview");
		MobileControls preview;
		try {
			preview = go.AddComponent<MobileControls>();
		} finally {
			buildingPreview = false;
		}
		ControlHintOverlay.AttachPreview(go, preview.safeAreaRoot, preview.HintTargets(preview.joystickRect), () => Destroy(go));
	}

	private void AttachControlHints(RectTransform joystick) {
		ControlHintOverlay.Attach(gameObject, safeAreaRoot, HintTargets(joystick));
	}

	private ControlHintOverlay.Target[] HintTargets(RectTransform joystick) {
		return new[] {
			new ControlHintOverlay.Target {
				rect = joystick, title = "AIM", key = "WASD",
				text = "Drag to turn your ship."
			},
			new ControlHintOverlay.Target {
				rect = (RectTransform)safeAreaRoot.Find("FIREButton"), title = "FIRE", key = "ENTER",
				text = "Shoot. The recoil pushes your ship back!"
			},
			new ControlHintOverlay.Target {
				rect = (RectTransform)safeAreaRoot.Find("DASHButton"), title = "DASH", key = "SPACE",
				text = "Hold to dash in a circle. Drag up or down to flip the way."
			},
			new ControlHintOverlay.Target {
				rect = (RectTransform)safeAreaRoot.Find("POWERButton"), title = "POWER", key = "'",
				text = "Use the item you picked up."
			}
		};
	}

	// The POWER button shows whatever item the player is holding, in that item's colour.
	private void BuildPowerButtonDisplay(bool showKeyHints) {
		Transform power = safeAreaRoot.Find("POWERButton");
		if (power == null) return;

		powerBackground = power.GetComponent<Image>();
		powerLabel = power.Find("Label").gameObject;

		powerBackgrounds = new[] {
			powerBackground.sprite, // nothing held
			ButtonSprite(new Color32(0xc0, 0x4a, 0x1c, 235), SmallButtonSize), // missile
			ButtonSprite(new Color32(0x2a, 0x9a, 0x52, 235), SmallButtonSize), // repair
			ButtonSprite(new Color32(0x1f, 0x6f, 0xb0, 235), SmallButtonSize), // shield
			ButtonSprite(new Color32(0xb0, 0x30, 0x80, 235), SmallButtonSize), // laser
			ButtonSprite(new Color32(0x80, 0x5a, 0x1c, 235), SmallButtonSize), // mine
			ButtonSprite(new Color32(0x1f, 0x86, 0x86, 235), SmallButtonSize)  // clone
		};

		GameObject iconGo = new GameObject("ItemIcon", typeof(RectTransform), typeof(Image));
		iconGo.transform.SetParent(power, false);
		RectTransform iconRect = (RectTransform)iconGo.transform;
		iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 0.5f);
		iconRect.sizeDelta = new Vector2(84f, 84f);
		iconRect.anchoredPosition = new Vector2(0f, showKeyHints ? 18f : 0f);
		powerIcon = iconGo.GetComponent<Image>();
		powerIcon.preserveAspect = true;
		powerIcon.raycastTarget = false;
		powerIcon.enabled = false;
		// Keep the key hint above the icon so it stays readable.
		Transform hint = power.Find("Hint");
		if (hint != null) hint.SetAsLastSibling();
	}

	private void UpdatePowerButton() {
		if (powerBackground == null) return;

		PowerUpType held = ItemSystem.GetLocalHeld();
		if (shownItem == held) return;
		shownItem = held;

		Sprite icon = ItemIcons.Get(held);
		powerIcon.sprite = icon;
		powerIcon.enabled = icon != null;

		int index = held switch {
			PowerUpType.Missile => 1,
			PowerUpType.Repair => 2,
			PowerUpType.Shield => 3,
			PowerUpType.Lazer => 4,
			PowerUpType.Mine => 5,
			PowerUpType.Clone => 6,
			_ => 0
		};
		powerBackground.sprite = powerBackgrounds[index];

		// The word POWER makes room for the item icon; the key hint stays.
		powerLabel.SetActive(icon == null);
	}

	private void RegisterLayoutItem(string key, RectTransform rect) {
		rect.gameObject.AddComponent<MobileLayoutDrag>();
		layoutItems.Add(new LayoutItem { key = key, rect = rect, defaultPosition = rect.anchoredPosition });
	}

	private void LoadLayout() {
		foreach (LayoutItem item in layoutItems) {
			string prefix = LayoutPrefix + item.key;
			if (!PlayerPrefs.HasKey(prefix + ".x") || !PlayerPrefs.HasKey(prefix + ".y")) continue;
			item.rect.anchoredPosition = new Vector2(PlayerPrefs.GetFloat(prefix + ".x"), PlayerPrefs.GetFloat(prefix + ".y"));
		}
	}

	// ---- Size and side (Settings) -------------------------------------------------------------------------------

	// Positions are saved for the right-handed layout; left-handed play shows them mirrored.
	private bool mirrored;

	private void ApplyControlSettings() {
		SetMirrored(GameSettings.LeftHanded);
		float scale = GameSettings.ControlScale;
		foreach (LayoutItem item in layoutItems) item.rect.localScale = Vector3.one * scale;
	}

	private void SetMirrored(bool mirror) {
		if (mirror == mirrored) return;
		mirrored = mirror;
		foreach (LayoutItem item in layoutItems) MirrorRect(item.rect);

		// The DASH direction arrows sit on the side of the button that faces the middle of the screen.
		Transform dash = safeAreaRoot.Find("DASHButton");
		if (dash == null) return;
		foreach (string arrow in new[] { "ClockwiseArrow", "CounterClockwiseArrow" }) {
			RectTransform rect = dash.Find(arrow) as RectTransform;
			if (rect != null) rect.anchoredPosition = new Vector2(-rect.anchoredPosition.x, rect.anchoredPosition.y);
		}
	}

	private static void MirrorRect(RectTransform rect) {
		rect.anchorMin = new Vector2(1f - rect.anchorMin.x, rect.anchorMin.y);
		rect.anchorMax = new Vector2(1f - rect.anchorMax.x, rect.anchorMax.y);
		rect.anchoredPosition = new Vector2(-rect.anchoredPosition.x, rect.anchoredPosition.y);
	}

	private void SaveLayout() {
		bool wasMirrored = mirrored;
		SetMirrored(false);
		foreach (LayoutItem item in layoutItems) {
			string prefix = LayoutPrefix + item.key;
			PlayerPrefs.SetFloat(prefix + ".x", item.rect.anchoredPosition.x);
			PlayerPrefs.SetFloat(prefix + ".y", item.rect.anchoredPosition.y);
		}
		PlayerPrefs.Save();
		SetMirrored(wasMirrored);
	}

	private void ResetLayout() {
		bool wasMirrored = mirrored;
		SetMirrored(false);
		foreach (LayoutItem item in layoutItems) {
			string prefix = LayoutPrefix + item.key;
			PlayerPrefs.DeleteKey(prefix + ".x");
			PlayerPrefs.DeleteKey(prefix + ".y");
			item.rect.anchoredPosition = item.defaultPosition;
		}
		PlayerPrefs.Save();
		SetMirrored(wasMirrored);
	}

	private void SetEditing(bool editing) {
		IsEditing = editing;
		layoutToggleButton.SetActive(false);
		layoutEditPanel.SetActive(editing);

		// Drop any aim or held input so nothing sticks when switching modes.
		AimInput = Vector2.zero;
		joystickPad.knob.anchoredPosition = Vector2.zero;

		foreach (LayoutItem item in layoutItems) {
			item.rect.GetComponent<Image>().color = editing ? EditTint : Color.white;
		}

		if (!editing) SaveLayout();
	}

	private void BuildLayoutEditor() {
		layoutToggleButton = CreateTextButton(safeAreaRoot, "LAYOUT", new Vector2(240f, 72f), new Vector2(0.5f, 0f),
			new Vector2(0f, 24f), PixelUI.PanelLight, () => SetEditing(true));

		layoutEditPanel = new GameObject("LayoutEditPanel", typeof(RectTransform));
		layoutEditPanel.transform.SetParent(safeAreaRoot, false);
		RectTransform panelRect = (RectTransform)layoutEditPanel.transform;
		panelRect.anchorMin = Vector2.zero;
		panelRect.anchorMax = Vector2.one;
		panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;

		Image hint = PixelUI.PixelText(panelRect, "DRAG THE CONTROLS TO MOVE THEM", 4f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(hint.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -200f), hint.rectTransform.sizeDelta);

		CreateTextButton(panelRect, "DONE", new Vector2(240f, 72f), new Vector2(0.5f, 0f),
			new Vector2(-135f, 24f), PixelUI.Blue, () => SetEditing(false));
		CreateTextButton(panelRect, "RESET", new Vector2(240f, 72f), new Vector2(0.5f, 0f),
			new Vector2(135f, 24f), PixelUI.Red, ResetLayout);

		layoutEditPanel.SetActive(false);
		layoutToggleButton.SetActive(false);
	}

	private static GameObject CreateTextButton(Transform parent, string text, Vector2 size, Vector2 anchor, Vector2 position, Color color, UnityAction onClick) {
		PixelButton button = PixelUI.Button(parent, text, size, color, onClick, 4f);
		RectTransform rect = button.Rect;
		rect.anchorMin = rect.anchorMax = anchor;
		rect.pivot = new Vector2(0.5f, 0f);
		rect.sizeDelta = size;
		rect.anchoredPosition = position;
		return button.gameObject;
	}

	// A round button anchored to the bottom-right corner; position is the button centre relative to that corner.
	private void CreateButton(MobileButtonKind kind, string text, string keyHint, float size, Vector2 position, Color fill, float fontSize) {
		GameObject buttonGo = new GameObject(text + "Button", typeof(RectTransform), typeof(Image), typeof(MobileActionButton));
		buttonGo.transform.SetParent(safeAreaRoot, false);
		RectTransform rect = (RectTransform)buttonGo.transform;
		rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = new Vector2(size, size);
		rect.anchoredPosition = position;
		buttonGo.GetComponent<Image>().sprite = ButtonSprite(fill, size);
		buttonGo.GetComponent<MobileActionButton>().kind = kind;
		RegisterLayoutItem(kind.ToString(), rect);

		// Pixel-font label, with the keyboard key underneath on PC. `fontSize` is the label's pixel size.
		bool hasHint = !string.IsNullOrEmpty(keyHint);
		Image label = PixelUI.PixelText(rect, text, fontSize, PixelUI.Text, Color.Lerp(PixelUI.Text, PixelUI.Cyan, 0.35f));
		label.gameObject.name = "Label";
		PixelUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, hasHint ? fontSize * 4.25f : 0f), label.rectTransform.sizeDelta);
		label.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		if (hasHint) {
			Image hint = PixelUI.PixelText(rect, keyHint, Mathf.Max(3f, fontSize * 0.5f), PixelUI.Yellow);
			hint.gameObject.name = "Hint";
			PixelUI.Place(hint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -fontSize * 4.25f), hint.rectTransform.sizeDelta);
			hint.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		}

		// Arrows beside DASH show the drag directions: up = clockwise, down = counter-clockwise.
		if (kind == MobileButtonKind.Dash) {
			MobileActionButton action = buttonGo.GetComponent<MobileActionButton>();
			action.clockwiseArrow = CreateArrow(rect, "ClockwiseArrow", new Vector2(-(size / 2f + 35f), 32f), false);
			action.counterClockwiseArrow = CreateArrow(rect, "CounterClockwiseArrow", new Vector2(-(size / 2f + 35f), -32f), true);
			action.ShowArrows(null);
		}
	}

	private static Image CreateArrow(RectTransform parent, string name, Vector2 position, bool pointDown) {
		GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
		go.transform.SetParent(parent, false);
		RectTransform rect = (RectTransform)go.transform;
		rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = new Vector2(ArrowSize, ArrowSize);
		rect.anchoredPosition = position;
		if (pointDown) rect.localEulerAngles = new Vector3(0f, 0f, 180f);

		Image image = go.GetComponent<Image>();
		image.sprite = CreateTriangleSprite();
		image.raycastTarget = false;
		return image;
	}

	// An upward-pointing pixel triangle with a dark outline.
	private static Sprite CreateTriangleSprite() {
		string[] rows = {
			"....##....",
			"...#WW#...",
			"...#WW#...",
			"..#WWWW#..",
			"..#WWWW#..",
			".#WWWWWW#.",
			".#WWWWWW#.",
			"##########",
		};
		int width = rows[0].Length;
		int height = rows.Length;
		Color32 outline = PixelUI.Edge;
		Color32[] pixels = new Color32[width * height];
		for (int row = 0; row < height; row++) {
			for (int x = 0; x < width; x++) {
				char c = rows[row][x];
				pixels[(height - 1 - row) * width + x] = c == '#' ? outline : c == 'W' ? (Color32)Color.white : new Color32(0, 0, 0, 0);
			}
		}

		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Point
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
	}

	private static Sprite ButtonSprite(Color fill, float uiSize) {
		return CreateCircleSprite(fill, Color.Lerp(fill, Color.white, 0.45f), uiSize, false);
	}

	// A pixel-art disc drawn at one texture pixel per PixelUI.PixelScale units of its on-screen size, so every
	// control shares the same chunky pixel size: dark outline, light rim, a highlight at the top-left and shade at
	// the bottom-right. `ring` draws only the rim with a see-through middle (the joystick base).
	private static Sprite CreateCircleSprite(Color fill, Color border, float uiSize, bool ring) {
		int size = Mathf.Max(16, Mathf.RoundToInt(uiSize / PixelUI.PixelScale));
		float centre = (size - 1) / 2f;
		float radius = size / 2f - 0.5f;
		Color highlight = Color.Lerp(fill, Color.white, 0.3f);
		Color shade = Color.Lerp(fill, Color.black, 0.3f);

		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float dx = x - centre;
				float dy = y - centre;
				float distance = Mathf.Sqrt(dx * dx + dy * dy);

				Color color;
				if (distance > radius) color = Color.clear;
				else if (distance > radius - 1f) color = PixelUI.Edge;
				else if (distance > radius - 3f) color = border;
				else if (distance > radius - 5f && dx < 0f && dy > 0f) color = ring ? Color.Lerp(fill, border, 0.25f) : highlight;
				else if (distance > radius - 5f && dx > 0f && dy < 0f) color = shade;
				else color = fill;

				// The joystick base gets a faint inner ring so it reads as a pad, not a button.
				if (ring && distance <= radius - 5f && distance > radius * 0.55f && distance <= radius * 0.55f + 1f) color = border;

				pixels[y * size + x] = color;
			}
		}

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Point
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
	}
}

// Follows a single finger and turns it into a direction from the joystick centre.
public class MobileJoystickPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
	private const float DeadZone = 0.2f;

	public RectTransform knob;
	public float travel = 100f;

	private RectTransform rect;
	private bool held;
	private int pointerId;

	public bool IsHeld => held;

	private void Awake() {
		rect = (RectTransform)transform;
	}

	private void OnDisable() {
		Release();
	}

	public void OnPointerDown(PointerEventData eventData) {
		if (held || MobileControls.IsEditing) return;
		held = true;
		pointerId = eventData.pointerId;
		Move(eventData);
	}

	public void OnDrag(PointerEventData eventData) {
		if (!held || eventData.pointerId != pointerId) return;
		Move(eventData);
	}

	public void OnPointerUp(PointerEventData eventData) {
		if (!held || eventData.pointerId != pointerId) return;
		Release();
	}

	private void Move(PointerEventData eventData) {
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local);

		Vector2 clamped = Vector2.ClampMagnitude(local, travel);
		knob.anchoredPosition = clamped;
		MobileControls.AimInput = clamped.magnitude / travel > DeadZone ? clamped.normalized : Vector2.zero;
	}

	private void Release() {
		held = false;
		if (knob != null) knob.anchoredPosition = Vector2.zero;
		MobileControls.AimInput = Vector2.zero;
	}
}

public enum MobileButtonKind {
	Fire,
	Dash,
	PowerUp
}

// One on-screen button. Presses are queued in MobileControls and consumed by ShipInputHandler on its next tick.
public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler {
	private static readonly Color PressedTint = new Color(0.75f, 0.75f, 0.75f, 1f);

	// Screen pixels the finger must travel up or down from where it touched to pick a dash direction.
	private const float DashDragThreshold = 40f;

	private static readonly Color ArrowIdle = new Color(1f, 1f, 1f, 0.5f);
	private static readonly Color ArrowActive = new Color(1f, 0.85f, 0.3f, 1f);
	private static readonly Color ArrowInactive = new Color(1f, 1f, 1f, 0.25f);

	public MobileButtonKind kind;
	public Image clockwiseArrow;
	public Image counterClockwiseArrow;

	private Image image;
	private bool held;
	private float pressY;

	private void Awake() {
		image = GetComponent<Image>();
	}

	private void OnDisable() {
		if (held) ReleaseButton();
	}

	public void OnPointerDown(PointerEventData eventData) {
		if (held || MobileControls.IsEditing) return;
		held = true;
		MobileControls.Press(kind);
		image.color = PressedTint;
		pressY = eventData.position.y;
		ShowArrows(ArcDashDirection.CounterClockwise);
	}

	// Dash only: hold and drag up to orbit clockwise, drag down to orbit counter-clockwise.
	public void OnDrag(PointerEventData eventData) {
		if (kind != MobileButtonKind.Dash || !held) return;

		float offset = eventData.position.y - pressY;
		if (offset > DashDragThreshold) {
			MobileControls.RequestDashDirection(ArcDashDirection.Clockwise);
			ShowArrows(ArcDashDirection.Clockwise);
		} else if (offset < -DashDragThreshold) {
			MobileControls.RequestDashDirection(ArcDashDirection.CounterClockwise);
			ShowArrows(ArcDashDirection.CounterClockwise);
		}
	}

	// Highlights the arrow for the direction in use, or shows both dimmed while the button is idle.
	public void ShowArrows(ArcDashDirection? active) {
		if (clockwiseArrow == null || counterClockwiseArrow == null) return;

		clockwiseArrow.color = active == null ? ArrowIdle : active == ArcDashDirection.Clockwise ? ArrowActive : ArrowInactive;
		counterClockwiseArrow.color = active == null ? ArrowIdle : active == ArcDashDirection.CounterClockwise ? ArrowActive : ArrowInactive;
	}

	public void OnPointerUp(PointerEventData eventData) {
		if (held) ReleaseButton();
	}

	private void ReleaseButton() {
		held = false;
		MobileControls.Release(kind);
		image.color = Color.white;
		ShowArrows(null);
	}
}

// Lets a control be dragged to a new place while MobileControls is in layout-edit mode.
public class MobileLayoutDrag : MonoBehaviour, IDragHandler {
	private RectTransform rect;
	private Canvas canvas;

	private void Awake() {
		rect = (RectTransform)transform;
		canvas = GetComponentInParent<Canvas>();
	}

	public void OnDrag(PointerEventData eventData) {
		if (!MobileControls.IsEditing) return;
		rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
	}
}
