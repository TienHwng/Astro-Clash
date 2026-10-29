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
	private const float ActionKnobSize = 56f; // the dot that follows the finger on DASH and POWER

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

	private static bool dashAimSet;
	private static Vector2 dashAim;

	// The way the DASH button was dragged to start this dash (screen space, unit length). False for a plain
	// press, which orbits around a point ahead of the ship as before.
	public static bool ConsumeDashAim(out Vector2 aim) {
		aim = dashAim;
		return Consume(ref dashAimSet);
	}

	// DASH works like a small joystick: the dash starts when the finger leaves the middle of the button
	// (aimed that way) or after a short hold without dragging (not aimed).
	internal static void StartDash(Vector2 aim) {
		dashAim = aim;
		dashAimSet = aim != Vector2.zero;
		dashPressed = true;
	}

	public static bool ConsumeFire() => Consume(ref firePressed);
	public static bool ConsumeDashPressed() => Consume(ref dashPressed);
	public static bool ConsumeDashReleased() => Consume(ref dashReleased);
	// POWER while holding a laser or missile: drag to aim (the ship turns to follow), let go to fire.
	// The item is used a moment after letting go, once the host has turned the ship the same way.
	private const float PowerFireDelay = 0.12f;
	private static bool powerAimSet;
	private static Vector2 powerAim;
	private static float powerFireAt = -1f;

	public static bool ConsumePowerUp() {
		if (powerFireAt >= 0f && Time.unscaledTime >= powerFireAt) {
			powerFireAt = -1f;
			powerAimSet = false;
			return true;
		}
		return Consume(ref powerUpPressed);
	}

	// The way POWER is being dragged (screen space, unit length), while aiming and until the shot goes.
	public static bool TryGetPowerAim(out Vector2 aim) {
		aim = powerAim;
		return powerAimSet;
	}

	internal static void AimPower(Vector2 aim) {
		powerAim = aim;
		powerAimSet = true;
	}

	internal static void FirePowerAim() {
		if (powerAimSet) powerFireAt = Time.unscaledTime + PowerFireDelay;
	}

	internal static void CancelPowerAim() {
		powerAimSet = false;
		powerFireAt = -1f;
	}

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
		firePressed = dashPressed = dashReleased = powerUpPressed = dashAimSet = false;
		CancelPowerAim();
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
		if (!hasShip) {
			firePressed = dashPressed = dashReleased = powerUpPressed = dashAimSet = false;
			CancelPowerAim();
		}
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

		// A preview opened from a menu covers that menu with its own starfield, so the title, buttons and name
		// field behind it do not show around the guide (and cannot be clicked through it).
		if (buildingPreview) PixelUI.Starfield(canvasGo.transform, 7, 3f, new Vector2(0.004f, 0.001f), true).raycastTarget = true;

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
		// DASH above and POWER below sit to its left. The game is made for phones, so no keyboard keys are
		// printed on them; Enter, Space and Q (or ') still work for testing on a PC.
		CreateButton(MobileButtonKind.Fire, "FIRE", FireSize, new Vector2(-200f, 210f), new Color32(0x1f, 0x7f, 0x9c, 235), 7f);
		CreateButton(MobileButtonKind.Dash, "DASH", SmallButtonSize, new Vector2(-440f, 370f), new Color32(0xc0, 0x72, 0x1c, 235), 4f);
		CreateButton(MobileButtonKind.PowerUp, "POWER", SmallButtonSize, new Vector2(-460f, 145f), new Color32(0x6a, 0x44, 0xb8, 235), 4f);

		BuildPowerButtonDisplay();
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
				rect = joystick, title = "AIM",
				text = "Drag to turn your ship."
			},
			new ControlHintOverlay.Target {
				rect = (RectTransform)safeAreaRoot.Find("FIREButton"), title = "FIRE",
				text = "Shoot. The recoil pushes your ship back!"
			},
			new ControlHintOverlay.Target {
				rect = (RectTransform)safeAreaRoot.Find("DASHButton"), title = "DASH",
				text = "Drag toward a side to curve that way. Hold to keep dashing."
			},
			new ControlHintOverlay.Target {
				rect = (RectTransform)safeAreaRoot.Find("POWERButton"), title = "POWER",
				text = "Use the item you picked up. Laser and missile: drag to aim, let go to fire."
			}
		};
	}

	// The POWER button shows whatever item the player is holding, in that item's colour.
	private void BuildPowerButtonDisplay() {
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
		iconRect.anchoredPosition = Vector2.zero;
		powerIcon = iconGo.GetComponent<Image>();
		powerIcon.preserveAspect = true;
		powerIcon.raycastTarget = false;
		powerIcon.enabled = false;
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
	private void CreateButton(MobileButtonKind kind, string text, float size, Vector2 position, Color fill, float fontSize) {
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

		// Pixel-font label in the middle. `fontSize` is the label's pixel size.
		Image label = PixelUI.PixelText(rect, text, fontSize, PixelUI.Text, Color.Lerp(PixelUI.Text, PixelUI.Cyan, 0.35f));
		label.gameObject.name = "Label";
		PixelUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, PixelUI.AccentShift(text, fontSize)), label.rectTransform.sizeDelta);
		label.rectTransform.pivot = new Vector2(0.5f, 0.5f);

		// DASH (always) and POWER (with a laser or missile) are small joysticks: a dot follows the finger.
		if (kind == MobileButtonKind.Dash || kind == MobileButtonKind.PowerUp) {
			GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
			knobGo.transform.SetParent(rect, false);
			RectTransform knob = (RectTransform)knobGo.transform;
			knob.anchorMin = knob.anchorMax = new Vector2(0.5f, 0.5f);
			knob.pivot = new Vector2(0.5f, 0.5f);
			knob.sizeDelta = new Vector2(ActionKnobSize, ActionKnobSize);
			Image knobImage = knobGo.GetComponent<Image>();
			knobImage.sprite = CreateCircleSprite(new Color32(0xff, 0xd1, 0x66, 230), PixelUI.Edge, ActionKnobSize, false);
			knobImage.raycastTarget = false;
			knobGo.SetActive(false);

			MobileActionButton action = buttonGo.GetComponent<MobileActionButton>();
			action.knob = knob;
			action.knobTravel = size / 2f - ActionKnobSize / 2f;
		}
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

	// How far the finger must move from where it touched (UI units, the same on every screen) to aim DASH or
	// POWER that way. DASH held still this long starts without aiming (orbiting ahead of the ship).
	private const float AimDistance = 26f;
	private const float DashHoldSeconds = 0.15f;

	public MobileButtonKind kind;
	public RectTransform knob;
	public float knobTravel;

	private Image image;
	private Canvas canvas;
	private bool held;
	private bool dashStarted;
	private bool aimingPower;   // this press is aiming a laser or missile
	private bool powerAimed;    // ...and the finger has left the middle at least once
	private float pressedAt;
	private Vector2 pressPosition;
	private Vector2 offset;

	private void Awake() {
		image = GetComponent<Image>();
		canvas = GetComponentInParent<Canvas>();
	}

	private void OnDisable() {
		if (aimingPower) MobileControls.CancelPowerAim();
		if (held) ReleaseButton();
	}

	private void Update() {
		if (held && kind == MobileButtonKind.Dash && !dashStarted && Time.unscaledTime - pressedAt >= DashHoldSeconds) {
			StartDash(Vector2.zero);
		}
	}

	public void OnPointerDown(PointerEventData eventData) {
		if (held || MobileControls.IsEditing) return;
		held = true;
		image.color = PressedTint;
		pressedAt = Time.unscaledTime;
		pressPosition = eventData.position;
		offset = Vector2.zero;

		aimingPower = kind == MobileButtonKind.PowerUp && ItemSystem.IsAimed(ItemSystem.GetLocalHeld());
		powerAimed = false;
		if (kind == MobileButtonKind.Dash || aimingPower) {
			dashStarted = false;
			ShowKnob(true);
			return;
		}
		MobileControls.Press(kind);
	}

	public void OnDrag(PointerEventData eventData) {
		if (!held || (kind != MobileButtonKind.Dash && !aimingPower)) return;

		// Finger travel in the button's own units (screen pixels / canvas scale / control size).
		float canvasScale = canvas != null ? canvas.scaleFactor : 1f;
		float controlScale = Mathf.Max(0.01f, transform.lossyScale.x / (canvas != null ? canvas.transform.lossyScale.x : 1f));
		offset = (eventData.position - pressPosition) / (canvasScale * controlScale);
		if (knob != null) knob.anchoredPosition = Vector2.ClampMagnitude(offset, knobTravel);

		bool outside = offset.magnitude >= AimDistance;
		if (aimingPower) {
			if (outside) {
				powerAimed = true;
				MobileControls.AimPower(offset.normalized);
			}
			return;
		}
		if (!dashStarted && outside) StartDash(offset.normalized);
	}

	public void OnPointerUp(PointerEventData eventData) {
		if (!held) return;

		if (aimingPower) {
			// Let go while aiming: fire. A quick tap: use it straight ahead, as before.
			// Dragged and then brought back to the middle: cancelled, the item is kept.
			if (offset.magnitude >= AimDistance) MobileControls.FirePowerAim();
			else if (!powerAimed) MobileControls.Press(kind);
			else MobileControls.CancelPowerAim();
			aimingPower = false;
		} else if (kind == MobileButtonKind.Dash && !dashStarted) {
			StartDash(Vector2.zero); // a quick tap still makes a short dash
		}
		ReleaseButton();
	}

	private void StartDash(Vector2 aim) {
		dashStarted = true;
		MobileControls.StartDash(aim);
	}

	private void ShowKnob(bool show) {
		if (knob == null) return;
		knob.anchoredPosition = Vector2.zero;
		knob.gameObject.SetActive(show);
		if (show) knob.SetAsLastSibling(); // above the item icon on POWER
	}

	private void ReleaseButton() {
		held = false;
		MobileControls.Release(kind);
		image.color = Color.white;
		ShowKnob(false);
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
