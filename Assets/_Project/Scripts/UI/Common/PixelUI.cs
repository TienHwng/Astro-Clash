using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Shared look for every menu: one colour palette, chunky pixel frames, pixel-font labels and the widgets built on them.
// Everything is drawn in code at 4 UI units per art pixel, on a 1920 x 1080 reference canvas.
public static class PixelUI {
	public const float PixelScale = 4f;
	public const float ReferenceWidth = 1920f;
	public const float ReferenceHeight = 1080f;

	public static readonly Color Background = new Color32(0x0b, 0x10, 0x20, 255);
	public static readonly Color Panel = new Color32(0x16, 0x1e, 0x34, 255);
	public static readonly Color PanelLight = new Color32(0x22, 0x2d, 0x4c, 255);
	public static readonly Color Edge = new Color32(0x0a, 0x0d, 0x17, 255);
	public static readonly Color Border = new Color32(0x3c, 0x4a, 0x70, 255);
	public static readonly Color Text = new Color32(0xe8, 0xec, 0xff, 255);
	public static readonly Color Muted = new Color32(0x8a, 0x96, 0xb8, 255);
	public static readonly Color Cyan = new Color32(0x4f, 0xc3, 0xe6, 255);
	public static readonly Color Yellow = new Color32(0xff, 0xd1, 0x66, 255);
	public static readonly Color Orange = new Color32(0xff, 0x9a, 0x2e, 255);
	public static readonly Color Green = new Color32(0x3f, 0xb8, 0x6a, 255);
	public static readonly Color Red = new Color32(0xd9, 0x4a, 0x4a, 255);
	public static readonly Color Purple = new Color32(0x7b, 0x52, 0xc9, 255);
	public static readonly Color Blue = new Color32(0x2f, 0x6f, 0xd6, 255);
	public static readonly Color Dim = new Color(0f, 0f, 0f, 0.7f);

	private static readonly Dictionary<string, Sprite> frameCache = new Dictionary<string, Sprite>();

	// ---- Canvas -----------------------------------------------------------------------------------------------

	// A screen-space canvas on its own, with a child that keeps its content inside the safe area. Returns that child.
	public static RectTransform CreateScreen(Transform parent, string name, int sortingOrder) {
		MatchHud.EnsureEventSystem();

		GameObject canvasGo = new GameObject(name);
		canvasGo.transform.SetParent(parent, false);

		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = sortingOrder;

		CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
		canvasGo.AddComponent<AdaptiveScaler>();
		canvasGo.AddComponent<GraphicRaycaster>();

		GameObject safe = new GameObject("SafeArea", typeof(RectTransform), typeof(SafeAreaFitter));
		safe.transform.SetParent(canvasGo.transform, false);
		return (RectTransform)safe.transform;
	}

	// ---- Layout helpers ---------------------------------------------------------------------------------------

	public static RectTransform NewRect(Transform parent, string name) {
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		return (RectTransform)go.transform;
	}

	public static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size) {
		rect.anchorMin = rect.anchorMax = anchor;
		rect.pivot = anchor;
		rect.anchoredPosition = position;
		rect.sizeDelta = size;
	}

	public static void Stretch(RectTransform rect, float inset = 0f) {
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.offsetMin = new Vector2(inset, inset);
		rect.offsetMax = new Vector2(-inset, -inset);
	}

	public static Image Fill(Transform parent, string name, Color color) {
		RectTransform rect = NewRect(parent, name);
		Stretch(rect);
		Image image = rect.gameObject.AddComponent<Image>();
		image.color = color;
		return image;
	}

	// ---- Frames -----------------------------------------------------------------------------------------------

	// A 12 x 12 pixel frame (dark outline, coloured border, cut corners) used as a 9-sliced sprite.
	// `raised` adds a light top edge and a dark bottom edge so it reads as a button.
	public static Sprite FrameSprite(Color fill, Color border, bool raised) {
		string key = $"{(Color32)fill}|{(Color32)border}|{raised}";
		if (frameCache.TryGetValue(key, out Sprite cached)) return cached;

		const int size = 12;
		Color light = Color.Lerp(fill, Color.white, 0.25f);
		Color dark = Color.Lerp(fill, Color.black, 0.35f);

		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				bool outer = x == 0 || y == 0 || x == size - 1 || y == size - 1;
				bool ring = x == 1 || y == 1 || x == size - 2 || y == size - 2;
				bool corner = (x == 0 || x == size - 1) && (y == 0 || y == size - 1);

				Color color = fill;
				if (corner) color = Color.clear;
				else if (outer) color = Edge;
				else if (ring) color = border;
				else if (raised && y == 2) color = dark;
				else if (raised && y == size - 3) color = light;
				pixels[y * size + x] = color;
			}
		}

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();

		Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
			SpriteMeshType.FullRect, new Vector4(4, 4, 4, 4));
		frameCache[key] = sprite;
		return sprite;
	}

	public static void ApplyFrame(Image image, Color fill, Color border, bool raised = false) {
		image.sprite = FrameSprite(fill, border, raised);
		image.type = Image.Type.Sliced;
		image.pixelsPerUnitMultiplier = 1f / PixelScale;
		image.color = Color.white;
	}

	public static Image Frame(Transform parent, string name, Color fill, Color border) {
		RectTransform rect = NewRect(parent, name);
		Image image = rect.gameObject.AddComponent<Image>();
		ApplyFrame(image, fill, border);
		return image;
	}

	// A framed panel with a pixel-font title bar. Returns the panel; put content below `titleHeight`.
	public static RectTransform Window(Transform parent, string name, string title, Vector2 size, Color accent) {
		Image panel = Frame(parent, name, Panel, Border);
		RectTransform rect = panel.rectTransform;
		Place(rect, new Vector2(0.5f, 0.5f), Vector2.zero, size);

		if (!string.IsNullOrEmpty(title)) {
			Image bar = Frame(rect, "TitleBar", PanelLight, accent);
			Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(size.x - 32f, 84f));
			Image label = PixelText(bar.rectTransform, title, 6f, Yellow, Orange);
			Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, label.rectTransform.sizeDelta);
		}
		return rect;
	}

	// ---- Text -------------------------------------------------------------------------------------------------

	public static Image PixelText(Transform parent, string text, float pixelSize, Color color) {
		return PixelText(parent, text, pixelSize, color, color);
	}

	public static Image PixelText(Transform parent, string text, float pixelSize, Color top, Color bottom) {
		RectTransform rect = NewRect(parent, "PixelText");
		Image image = rect.gameObject.AddComponent<Image>();
		image.raycastTarget = false;
		SetPixelText(image, text, pixelSize, top, bottom);
		return image;
	}

	// Text goes through Loc, so English keys show in the chosen language.
	public static void SetPixelText(Image image, string text, float pixelSize, Color top, Color bottom) {
		Sprite sprite = PixelFont.Render(Loc.T(text), top, bottom, PixelFont.DefaultOutline, PixelFont.DefaultShadow);
		image.sprite = sprite;
		image.rectTransform.sizeDelta = new Vector2(sprite.rect.width, sprite.rect.height) * pixelSize;
	}

	// Places a pixel label anchored to the top-left of its parent so the top of its letters (not of its accents)
	// is `lettersTop` below the parent's top. Accents rise into the space above, so a Vietnamese name with stacked
	// marks ("HỐ ĐEN", "CỔ ĐIỂN") never grows down into the text under it, and every title sits on the same line.
	public static void PlaceByLetters(Image image, string text, float x, float lettersTop) {
		PixelFont.MarkRows(Loc.T(text), out int above, out _);
		float pixel = image.sprite != null && image.sprite.rect.height > 0f ? image.rectTransform.sizeDelta.y / image.sprite.rect.height : 4f;
		Place(image.rectTransform, new Vector2(0f, 1f), new Vector2(x, -lettersTop + (1 + above) * pixel), image.rectTransform.sizeDelta);
	}

	// How far to move a centred pixel label up so its letters line up with labels without accents
	// (see PixelFont.AccentShift). Text goes through Loc, like SetPixelText.
	public static float AccentShift(string text, float pixelSize) {
		return PixelFont.AccentShift(Loc.T(text)) * pixelSize;
	}

	// The same, but steps the size down (as buttons do) until the text is at most `maxWidth` wide. For labels
	// with something beside them, where a longer translation would otherwise run into it.
	public static void SetPixelTextFit(Image image, string text, float pixelSize, float maxWidth, Color top, Color bottom) {
		SetPixelText(image, text, pixelSize, top, bottom);
		while (pixelSize > 2f && image.rectTransform.sizeDelta.x > maxWidth) {
			pixelSize -= 0.5f;
			SetPixelText(image, text, pixelSize, top, bottom);
		}
	}

	// Regular text (names, descriptions, scoreboards) uses VT323, a free pixel-style font that has every
	// Vietnamese letter (Resources/Fonts, SIL Open Font License). It is drawn a little larger than the size
	// asked for, since its letters are small for their size, and shrinks to fit its box when needed.
	private const float BodyFontScale = 1.2f;
	private static TMP_FontAsset bodyFont;
	private static bool bodyFontTried;

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetBodyFont() {
		bodyFont = null;
		bodyFontTried = false;
	}

	public static TMP_FontAsset BodyFont {
		get {
			if (bodyFontTried) return bodyFont;
			bodyFontTried = true;
			Font source = Resources.Load<Font>("Fonts/VT323-Regular");
			if (source == null) return null;
			bodyFont = TMP_FontAsset.CreateFontAsset(source);
			if (bodyFont == null) return null;
			bodyFont.name = "VT323 (runtime)";
			// Anything VT323 lacks (rare symbols) comes from the default font.
			if (TMP_Settings.defaultFontAsset != null) {
				bodyFont.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };
			}
			return bodyFont;
		}
	}

	// Regular text for names and descriptions that may hold any character.
	public static TextMeshProUGUI Label(Transform parent, string text, float size, Color color, TextAlignmentOptions alignment) {
		RectTransform rect = NewRect(parent, "Label");
		TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
		if (BodyFont != null) {
			label.font = BodyFont;
			size *= BodyFontScale;
			label.enableAutoSizing = true;
			label.fontSizeMin = size * 0.6f;
			label.fontSizeMax = size;
		}
		label.text = Loc.T(text);
		label.fontSize = size;
		label.color = color;
		label.alignment = alignment;
		label.raycastTarget = false;
		return label;
	}

	// ---- Widgets ----------------------------------------------------------------------------------------------

	public static PixelButton Button(Transform parent, string label, Vector2 size, Color fill, UnityAction onClick, float labelPixel = 4f) {
		RectTransform rect = NewRect(parent, label + "Button");
		rect.sizeDelta = size;
		Image image = rect.gameObject.AddComponent<Image>();
		Button button = rect.gameObject.AddComponent<Button>();
		button.transition = Selectable.Transition.None;
		DisableNavigation(button);
		button.onClick.AddListener(ScreenFx.Click);
		if (onClick != null) button.onClick.AddListener(onClick);

		PixelButton pixel = rect.gameObject.AddComponent<PixelButton>();
		pixel.Setup(image, button, fill, label, labelPixel);
		return pixel;
	}

	public static void DisableNavigation(Selectable selectable) {
		Navigation navigation = selectable.navigation;
		navigation.mode = Navigation.Mode.None;
		selectable.navigation = navigation;
	}

	public static TMP_InputField InputField(Transform parent, Vector2 size, string placeholder, string value, int characterLimit) {
		RectTransform rect = NewRect(parent, "InputField");
		rect.sizeDelta = size;
		rect.gameObject.SetActive(false); // configure before TMP_InputField wakes up

		Image frame = rect.gameObject.AddComponent<Image>();
		ApplyFrame(frame, Edge, Border);

		RectTransform area = NewRect(rect, "TextArea");
		Stretch(area);
		area.offsetMin = new Vector2(24f, 10f);
		area.offsetMax = new Vector2(-24f, -10f);
		area.gameObject.AddComponent<RectMask2D>();

		TextMeshProUGUI hint = Label(area, placeholder, size.y * 0.45f, Muted, TextAlignmentOptions.Left);
		hint.fontStyle = FontStyles.Italic;
		Stretch(hint.rectTransform);
		TextMeshProUGUI text = Label(area, string.Empty, size.y * 0.45f, Text, TextAlignmentOptions.Left);
		Stretch(text.rectTransform);

		TMP_InputField input = rect.gameObject.AddComponent<TMP_InputField>();
		input.textViewport = area;
		input.textComponent = text;
		input.placeholder = hint;
		input.characterLimit = characterLimit;
		input.targetGraphic = frame;
		input.transition = Selectable.Transition.None;
		input.text = value ?? string.Empty;
		DisableNavigation(input);

		rect.gameObject.SetActive(true);
		return input;
	}

	public static Slider Slider(Transform parent, Vector2 size, Color fill) {
		RectTransform rect = NewRect(parent, "Slider");
		rect.sizeDelta = size;
		rect.gameObject.SetActive(false);

		Image track = rect.gameObject.AddComponent<Image>();
		ApplyFrame(track, Edge, Border);

		RectTransform fillArea = NewRect(rect, "FillArea");
		Stretch(fillArea);
		fillArea.offsetMin = new Vector2(12f, 12f);
		fillArea.offsetMax = new Vector2(-12f, -12f);
		RectTransform fillRect = NewRect(fillArea, "Fill");
		Stretch(fillRect);
		Image fillImage = fillRect.gameObject.AddComponent<Image>();
		fillImage.color = fill;

		RectTransform handleArea = NewRect(rect, "HandleArea");
		Stretch(handleArea);
		handleArea.offsetMin = new Vector2(20f, 0f);
		handleArea.offsetMax = new Vector2(-20f, 0f);
		RectTransform handle = NewRect(handleArea, "Handle");
		handle.sizeDelta = new Vector2(40f, 0f);
		handle.anchorMin = new Vector2(0f, 0f);
		handle.anchorMax = new Vector2(0f, 1f);
		Image handleImage = handle.gameObject.AddComponent<Image>();
		ApplyFrame(handleImage, Text, Yellow, true);

		Slider slider = rect.gameObject.AddComponent<Slider>();
		slider.fillRect = fillRect;
		slider.handleRect = handle;
		slider.targetGraphic = handleImage;
		slider.transition = Selectable.Transition.None;
		slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
		slider.minValue = 0f;
		slider.maxValue = 1f;
		DisableNavigation(slider);

		rect.gameObject.SetActive(true);
		return slider;
	}

	// A "-  N  +" control, 330 x 80. `changed` runs with the new value after every press.
	public static RectTransform Stepper(Transform parent, int min, int max, int value, System.Action<int> changed) {
		RectTransform group = NewRect(parent, "Stepper");
		group.sizeDelta = new Vector2(330f, 80f);

		int current = Mathf.Clamp(value, min, max);
		Image label = PixelText(group, current.ToString(), 6f, Yellow);
		Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, label.rectTransform.sizeDelta);

		void Change(int delta) {
			current = Mathf.Clamp(current + delta, min, max);
			SetPixelText(label, current.ToString(), 6f, Yellow, Yellow);
			changed?.Invoke(current);
		}

		PixelButton minus = Button(group, "-", new Vector2(90f, 80f), PanelLight, () => Change(-1), 6f);
		Place(minus.Rect, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(90f, 80f));
		PixelButton plus = Button(group, "+", new Vector2(90f, 80f), PanelLight, () => Change(1), 6f);
		Place(plus.Rect, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(90f, 80f));
		return group;
	}

	// A vertical scrolling list. Add rows to the returned content; they are stacked top to bottom.
	public static RectTransform ScrollList(Transform parent, Vector2 size, float spacing) {
		RectTransform rect = NewRect(parent, "ScrollList");
		rect.sizeDelta = size;

		RectTransform viewport = NewRect(rect, "Viewport");
		Stretch(viewport);
		viewport.gameObject.AddComponent<RectMask2D>();
		Image catcher = viewport.gameObject.AddComponent<Image>();
		catcher.color = Color.clear; // lets drags on empty space scroll the list

		RectTransform content = NewRect(viewport, "Content");
		content.anchorMin = new Vector2(0f, 1f);
		content.anchorMax = new Vector2(1f, 1f);
		content.pivot = new Vector2(0.5f, 1f);
		content.offsetMin = content.offsetMax = Vector2.zero;

		VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
		layout.spacing = spacing;
		layout.childControlWidth = true;
		layout.childControlHeight = false;
		layout.childForceExpandWidth = true;
		layout.childForceExpandHeight = false;
		ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

		ScrollRect scroll = rect.gameObject.AddComponent<ScrollRect>();
		scroll.viewport = viewport;
		scroll.content = content;
		scroll.horizontal = false;
		scroll.movementType = ScrollRect.MovementType.Clamped;
		scroll.scrollSensitivity = 30f;
		return content;
	}

	// A list row of a fixed height for ScrollList content.
	public static RectTransform Row(RectTransform content, string name, float height, Color fill) {
		Image row = Frame(content, name, fill, Border);
		LayoutElement element = row.gameObject.AddComponent<LayoutElement>();
		element.preferredHeight = height;
		element.minHeight = height;
		return row.rectTransform;
	}

	public static void Clear(RectTransform content) {
		for (int i = content.childCount - 1; i >= 0; i--) {
			Object.Destroy(content.GetChild(i).gameObject);
		}
	}

	// ---- Background -------------------------------------------------------------------------------------------

	// A full-screen scrolling starfield, the same palette as the in-game space background.
	public static RawImage Starfield(Transform parent, int seed, float pixelSize, Vector2 drift, bool opaque) {
		const int size = 128;
		Color32 space = new Color32(0x08, 0x0b, 0x16, (byte)(opaque ? 255 : 0));
		Color32[] pixels = new Color32[size * size];
		for (int i = 0; i < pixels.Length; i++) pixels[i] = space;

		System.Random random = new System.Random(seed);
		for (int i = 0; i < 60; i++) {
			int x = random.Next(size);
			int y = random.Next(size);
			byte shade = (byte)(80 + random.Next(170));
			pixels[y * size + x] = new Color32(shade, shade, (byte)Mathf.Min(255, shade + 40), 255);
			if (i % 11 == 0) {
				Color32 glow = new Color32(0x3a, 0x4a, 0x7a, 255);
				pixels[y * size + (x + 1) % size] = glow;
				pixels[y * size + (x + size - 1) % size] = glow;
				pixels[((y + 1) % size) * size + x] = glow;
				pixels[((y + size - 1) % size) * size + x] = glow;
			}
		}

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Repeat
		};
		texture.SetPixels32(pixels);
		texture.Apply();

		RectTransform rect = NewRect(parent, "Starfield");
		Stretch(rect);
		RawImage image = rect.gameObject.AddComponent<RawImage>();
		image.texture = texture;
		image.raycastTarget = false;

		StarfieldScroll scroll = rect.gameObject.AddComponent<StarfieldScroll>();
		scroll.pixelSize = pixelSize;
		scroll.drift = drift;
		return image;
	}
}

// Keeps every layout inside the screen whatever its shape: screens narrower than 16:9 (iPad 4:3) keep the full
// 1920 reference width and gain height; wider screens (most phones) keep the 1080 height and gain width.
[RequireComponent(typeof(CanvasScaler))]
public class AdaptiveScaler : MonoBehaviour {
	private CanvasScaler scaler;
	private Vector2Int applied;

	private void Awake() {
		scaler = GetComponent<CanvasScaler>();
		Apply();
	}

	private void Update() {
		if (applied.x != Screen.width || applied.y != Screen.height) Apply();
	}

	private void Apply() {
		applied = new Vector2Int(Screen.width, Screen.height);
		if (Screen.height <= 0) return;
		float aspect = Screen.width / (float)Screen.height;
		scaler.matchWidthOrHeight = aspect < PixelUI.ReferenceWidth / PixelUI.ReferenceHeight ? 0f : 1f;
	}
}

// Keeps a RectTransform inside Screen.safeArea (notches, rounded corners, home indicator).
public class SafeAreaFitter : MonoBehaviour {
	private RectTransform rect;
	private Rect applied;
	private Vector2Int appliedScreen;

	private void Awake() {
		rect = (RectTransform)transform;
		Apply();
	}

	private void Update() {
		if (applied != Screen.safeArea || appliedScreen.x != Screen.width || appliedScreen.y != Screen.height) Apply();
	}

	private void Apply() {
		applied = Screen.safeArea;
		appliedScreen = new Vector2Int(Screen.width, Screen.height);
		if (Screen.width <= 0 || Screen.height <= 0) return;

		rect.anchorMin = new Vector2(applied.xMin / Screen.width, applied.yMin / Screen.height);
		rect.anchorMax = new Vector2(applied.xMax / Screen.width, applied.yMax / Screen.height);
		rect.offsetMin = rect.offsetMax = Vector2.zero;
	}
}

// Tiles the starfield texture at a fixed pixel size and slowly drifts it.
public class StarfieldScroll : MonoBehaviour {
	public float pixelSize = 3f;
	public Vector2 drift = new Vector2(0.004f, 0.002f);

	private RawImage image;
	private Vector2 offset;

	private void Awake() {
		image = GetComponent<RawImage>();
	}

	private void Update() {
		if (image == null || image.texture == null) return;

		RectTransform rect = image.rectTransform;
		float tileSize = image.texture.width * pixelSize;
		offset += drift * Time.unscaledDeltaTime;
		offset.x %= 1f;
		offset.y %= 1f;
		image.uvRect = new Rect(offset.x, offset.y, rect.rect.width / tileSize, rect.rect.height / tileSize);
	}
}

// A pixel-frame button: lighter on hover, pushed down while pressed, greyed out when disabled.
public class PixelButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler {
	private const float PressOffset = 4f;

	private Image image;
	private Button button;
	private Image label;
	private Color fill;
	private float labelPixel;
	private string labelText;
	private float labelShift; // lifts labels with accents so all button words sit on the same line
	private bool hovered;
	private bool pressed;

	public Button Button => button;
	public RectTransform Rect => (RectTransform)transform;

	internal void Setup(Image frame, Button uiButton, Color fillColor, string text, float pixelSize) {
		image = frame;
		button = uiButton;
		fill = fillColor;
		labelPixel = pixelSize;
		label = PixelUI.PixelText(transform, text, pixelSize, PixelUI.Text);
		PixelUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), label.rectTransform.sizeDelta);
		labelText = text;
		FitLabel();
		Refresh();
	}

	public void SetLabel(string text) {
		if (text == labelText) return;
		labelText = text;
		PixelUI.SetPixelText(label, text, labelPixel, PixelUI.Text, PixelUI.Text);
		FitLabel();
		Refresh();
	}

	// A label wider than the button (often a translation) is drawn with smaller pixels until it fits.
	private void FitLabel() {
		float room = ((RectTransform)transform).sizeDelta.x - 24f;
		float pixel = labelPixel;
		while (pixel > 2f && label.rectTransform.sizeDelta.x > room) {
			pixel -= 0.5f;
			PixelUI.SetPixelText(label, labelText, pixel, PixelUI.Text, PixelUI.Text);
		}
		labelShift = PixelUI.AccentShift(labelText, pixel);
	}

	public void SetFill(Color color) {
		fill = color;
		Refresh();
	}

	public void SetInteractable(bool interactable) {
		button.interactable = interactable;
		Refresh();
	}

	public void OnPointerDown(PointerEventData eventData) {
		pressed = true;
		Refresh();
	}

	public void OnPointerUp(PointerEventData eventData) {
		pressed = false;
		Refresh();
	}

	public void OnPointerEnter(PointerEventData eventData) {
		hovered = true;
		Refresh();
	}

	public void OnPointerExit(PointerEventData eventData) {
		hovered = false;
		pressed = false;
		Refresh();
	}

	private void OnDisable() {
		hovered = pressed = false;
		Refresh();
	}

	private void Refresh() {
		if (image == null) return;

		bool enabledState = button == null || button.interactable;
		Color color = fill;
		if (!enabledState) color = Color.Lerp(fill, PixelUI.Panel, 0.65f);
		else if (pressed) color = Color.Lerp(fill, Color.black, 0.2f);
		else if (hovered) color = Color.Lerp(fill, Color.white, 0.15f);

		PixelUI.ApplyFrame(image, color, Color.Lerp(color, Color.white, 0.35f), !pressed);
		if (label != null) {
			label.rectTransform.anchoredPosition = new Vector2(0f, (pressed ? 2f - PressOffset : 2f) + labelShift);
			label.color = enabledState ? Color.white : new Color(1f, 1f, 1f, 0.45f);
		}
	}
}
