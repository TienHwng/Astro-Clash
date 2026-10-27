using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// On-screen aim joystick (bottom-left) plus FIRE, DASH and POWER-UP buttons (bottom-right), shown on every platform.
// On PC the joystick can be dragged with the mouse or driven with WASD / arrow keys.
// Built in code so no scene changes are needed; MatchManager adds this component to itself.
// ShipInputHandler reads AimInput and the Consume...() methods while IsActive is true.
// The LAYOUT button lets the player drag every control to a new spot; positions are saved in PlayerPrefs.
public class MobileControls : MonoBehaviour {
	private const float JoystickSize = 320f;
	private const float KnobSize = 130f;
	private const float FireSize = 240f;
	private const float SmallButtonSize = 170f;
	private const float Margin = 80f;
	private const float ArrowSize = 36f;

	private const string LayoutPrefix = "MobileLayout.";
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
	private TextMeshProUGUI powerLabel;
	private string powerIdleText;
	private string powerHeldText;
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
	}

	private void OnEnable() {
		IsActive = true;
	}

	private void OnDisable() {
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
		canvas.sortingOrder = 90; // below MatchHud (100) so the result screen covers the controls

		CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;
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
		baseImage.sprite = CreateCircleSprite(new Color(0.09f, 0.16f, 0.3f, 0.7f), new Color(0.4f, 0.6f, 0.85f, 1f), 0.04f);

		GameObject knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image));
		knobGo.transform.SetParent(baseRect, false);
		RectTransform knobRect = (RectTransform)knobGo.transform;
		knobRect.sizeDelta = new Vector2(KnobSize, KnobSize);
		Image knobImage = knobGo.GetComponent<Image>();
		knobImage.sprite = CreateCircleSprite(new Color(0.27f, 0.42f, 0.6f, 0.95f), new Color(0.7f, 0.85f, 1f, 1f), 0.08f);
		knobImage.raycastTarget = false;

		MobileJoystickPad pad = baseGo.GetComponent<MobileJoystickPad>();
		pad.knob = knobRect;
		pad.travel = JoystickSize / 2f - KnobSize / 2f;
		joystickPad = pad;

		// Action buttons, laid out like the design mock-up: FIRE on the left, DASH above and POWER-UP below on the right.
		bool showKeyHints = !Application.isMobilePlatform;
		CreateButton(MobileButtonKind.Fire, "FIRE", showKeyHints ? "Enter" : null, FireSize, new Vector2(-420f, 200f),
			new Color(0.09f, 0.45f, 0.55f, 0.9f), 56f);
		CreateButton(MobileButtonKind.Dash, "DASH", showKeyHints ? "Space" : null, SmallButtonSize, new Vector2(-140f, 360f),
			new Color(0.65f, 0.42f, 0.12f, 0.9f), 38f);
		CreateButton(MobileButtonKind.PowerUp, "POWER", showKeyHints ? "'" : null, SmallButtonSize, new Vector2(-165f, 165f),
			new Color(0.45f, 0.25f, 0.65f, 0.9f), 38f);

		BuildPowerButtonDisplay(showKeyHints);

		LoadLayout();
		BuildLayoutEditor();
	}

	// The POWER button shows whatever item the player is holding, in that item's colour.
	private void BuildPowerButtonDisplay(bool showKeyHints) {
		Transform power = safeAreaRoot.Find("POWERButton");
		if (power == null) return;

		powerBackground = power.GetComponent<Image>();
		powerLabel = power.Find("Label").GetComponent<TextMeshProUGUI>();
		powerIdleText = powerLabel.text;
		powerHeldText = showKeyHints ? "'" : string.Empty;

		powerBackgrounds = new[] {
			powerBackground.sprite, // nothing held
			CreateCircleSprite(new Color(0.75f, 0.3f, 0.1f, 0.9f), new Color(0.85f, 0.95f, 1f, 1f), 0.04f), // missile
			CreateCircleSprite(new Color(0.15f, 0.55f, 0.3f, 0.9f), new Color(0.85f, 0.95f, 1f, 1f), 0.04f), // repair
			CreateCircleSprite(new Color(0.1f, 0.45f, 0.65f, 0.9f), new Color(0.85f, 0.95f, 1f, 1f), 0.04f), // shield
			CreateCircleSprite(new Color(0.7f, 0.2f, 0.5f, 0.9f), new Color(0.85f, 0.95f, 1f, 1f), 0.04f), // laser
			CreateCircleSprite(new Color(0.5f, 0.35f, 0.1f, 0.9f), new Color(0.85f, 0.95f, 1f, 1f), 0.04f), // mine
			CreateCircleSprite(new Color(0.15f, 0.5f, 0.5f, 0.9f), new Color(0.85f, 0.95f, 1f, 1f), 0.04f)  // clone
		};

		GameObject iconGo = new GameObject("ItemIcon", typeof(RectTransform), typeof(Image));
		iconGo.transform.SetParent(power, false);
		RectTransform iconRect = (RectTransform)iconGo.transform;
		iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 0.5f);
		iconRect.sizeDelta = new Vector2(110f, 110f);
		iconRect.anchoredPosition = new Vector2(0f, 8f);
		powerIcon = iconGo.GetComponent<Image>();
		powerIcon.preserveAspect = true;
		powerIcon.raycastTarget = false;
		powerIcon.enabled = false;
		// Keep the label above the icon so the key hint stays readable.
		powerLabel.transform.SetAsLastSibling();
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

		if (icon == null) {
			powerLabel.text = powerIdleText;
			powerLabel.alignment = TextAlignmentOptions.Center;
		} else {
			powerLabel.text = powerHeldText;
			powerLabel.alignment = TextAlignmentOptions.Bottom;
			powerLabel.margin = new Vector4(0f, 0f, 0f, 14f);
		}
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

	private void SaveLayout() {
		foreach (LayoutItem item in layoutItems) {
			string prefix = LayoutPrefix + item.key;
			PlayerPrefs.SetFloat(prefix + ".x", item.rect.anchoredPosition.x);
			PlayerPrefs.SetFloat(prefix + ".y", item.rect.anchoredPosition.y);
		}
		PlayerPrefs.Save();
	}

	private void ResetLayout() {
		foreach (LayoutItem item in layoutItems) {
			string prefix = LayoutPrefix + item.key;
			PlayerPrefs.DeleteKey(prefix + ".x");
			PlayerPrefs.DeleteKey(prefix + ".y");
			item.rect.anchoredPosition = item.defaultPosition;
		}
		PlayerPrefs.Save();
	}

	private void SetEditing(bool editing) {
		IsEditing = editing;
		layoutToggleButton.SetActive(!editing);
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
		layoutToggleButton = CreateTextButton(safeAreaRoot, "LAYOUT", new Vector2(220f, 70f), new Vector2(0.5f, 0f),
			new Vector2(0f, 30f), new Color(0.1f, 0.15f, 0.25f, 0.8f), () => SetEditing(true));

		layoutEditPanel = new GameObject("LayoutEditPanel", typeof(RectTransform));
		layoutEditPanel.transform.SetParent(safeAreaRoot, false);
		RectTransform panelRect = (RectTransform)layoutEditPanel.transform;
		panelRect.anchorMin = Vector2.zero;
		panelRect.anchorMax = Vector2.one;
		panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;

		TextMeshProUGUI hint = new GameObject("Hint", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
		hint.transform.SetParent(panelRect, false);
		hint.text = "Drag the joystick and buttons to move them";
		hint.fontSize = 44f;
		hint.alignment = TextAlignmentOptions.Center;
		hint.color = new Color(1f, 0.85f, 0.4f);
		hint.raycastTarget = false;
		hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = new Vector2(0.5f, 1f);
		hint.rectTransform.pivot = new Vector2(0.5f, 1f);
		hint.rectTransform.anchoredPosition = new Vector2(0f, -200f);
		hint.rectTransform.sizeDelta = new Vector2(1400f, 80f);

		CreateTextButton(panelRect, "DONE", new Vector2(220f, 70f), new Vector2(0.5f, 0f),
			new Vector2(-130f, 30f), new Color(0.2f, 0.55f, 1f, 0.95f), () => SetEditing(false));
		CreateTextButton(panelRect, "RESET", new Vector2(220f, 70f), new Vector2(0.5f, 0f),
			new Vector2(130f, 30f), new Color(0.5f, 0.2f, 0.2f, 0.95f), ResetLayout);

		layoutEditPanel.SetActive(false);
	}

	private static GameObject CreateTextButton(Transform parent, string text, Vector2 size, Vector2 anchor, Vector2 position, Color color, UnityAction onClick) {
		GameObject go = new GameObject(text + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
		go.transform.SetParent(parent, false);
		RectTransform rect = (RectTransform)go.transform;
		rect.anchorMin = rect.anchorMax = anchor;
		rect.pivot = new Vector2(0.5f, 0f);
		rect.sizeDelta = size;
		rect.anchoredPosition = position;
		go.GetComponent<Image>().color = color;
		Button button = go.GetComponent<Button>();
		button.onClick.AddListener(onClick);
		Navigation navigation = button.navigation;
		navigation.mode = Navigation.Mode.None;
		button.navigation = navigation;

		TextMeshProUGUI label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
		label.transform.SetParent(rect, false);
		label.text = text;
		label.fontSize = 36f;
		label.fontStyle = FontStyles.Bold;
		label.alignment = TextAlignmentOptions.Center;
		label.color = Color.white;
		label.raycastTarget = false;
		label.rectTransform.anchorMin = Vector2.zero;
		label.rectTransform.anchorMax = Vector2.one;
		label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
		return go;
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
		buttonGo.GetComponent<Image>().sprite = CreateCircleSprite(fill, new Color(0.85f, 0.95f, 1f, 1f), 0.04f);
		buttonGo.GetComponent<MobileActionButton>().kind = kind;
		RegisterLayoutItem(kind.ToString(), rect);

		GameObject labelGo = new GameObject("Label", typeof(RectTransform));
		labelGo.transform.SetParent(rect, false);
		TextMeshProUGUI label = labelGo.AddComponent<TextMeshProUGUI>();
		label.text = string.IsNullOrEmpty(keyHint) ? text : $"{text}\n<size=55%>{keyHint}</size>";
		label.fontSize = fontSize;
		label.fontStyle = FontStyles.Bold;
		label.alignment = TextAlignmentOptions.Center;
		label.color = Color.white;
		label.raycastTarget = false;
		RectTransform labelRect = label.rectTransform;
		labelRect.anchorMin = Vector2.zero;
		labelRect.anchorMax = Vector2.one;
		labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;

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

	// An upward-pointing triangle, drawn once into a small texture.
	private static Sprite CreateTriangleSprite() {
		const int size = 128;

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear
		};

		Color[] pixels = new Color[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float nx = (x + 0.5f) / size;
				float ny = (y + 0.5f) / size;
				float sideDistance = (0.5f * (1f - ny) - Mathf.Abs(nx - 0.5f)) * size * 0.9f;
				float baseDistance = ny * size;
				float alpha = Mathf.Clamp01(Mathf.Min(sideDistance, baseDistance));
				pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
			}
		}

		texture.SetPixels(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
	}

	// A filled disc with a lighter outline, drawn once into a small texture.
	private static Sprite CreateCircleSprite(Color fill, Color border, float borderWidth) {
		const int size = 256;
		const float radius = size / 2f;

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear
		};

		Color[] pixels = new Color[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius, radius)) / radius;
				float edge = Mathf.Clamp01((1f - distance) * radius);
				float borderMix = Mathf.Clamp01((distance - (1f - borderWidth)) * radius);
				Color color = Color.Lerp(fill, border, borderMix);
				color.a *= edge;
				pixels[y * size + x] = color;
			}
		}

		texture.SetPixels(pixels);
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
