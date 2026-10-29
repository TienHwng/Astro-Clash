using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// A one-time guide over the on-screen controls for a new player. The screen dims, each control gets a blinking
// yellow box with a number, and one panel in the middle explains the numbers. Nothing is placed next to the
// controls themselves, so moved controls (LAYOUT) and small screens cannot make the text overlap.
// Shown when the first match starts (during the countdown); a tap, any key, or a few seconds close it.
public class ControlHintOverlay : MonoBehaviour {
	private const string ShownKey = "Hints.ControlsShown";
	private const float AutoCloseSeconds = 12f;
	private const float IgnoreInputSeconds = 0.5f; // so a key held from the menu does not close it at once

	private const int OrderAboveControls = 60; // in a match: 90 + 60, above the match HUD (100)
	private const float PanelWidth = 820f;
	private const float RowHeight = 104f;
	private const float BadgeSize = 80f;

	public struct Target {
		public RectTransform rect;
		public string title;
		public string text;
		public string key; // keyboard key on PC, null on phones
	}

	private RectTransform root;
	private Target[] targets;
	private GameObject overlay;
	private float openedAt;
	private bool done;

	// Preview from the menus (Settings > GUIDE): open at once, without waiting for a match, and tell the
	// owner when closed so it can remove its sample controls.
	private bool preview;
	private System.Action closed;

	public static bool AlreadyShown => PlayerPrefs.GetInt(ShownKey, 0) == 1;

	// While the guide is up, the match HUD holds its beginner tips back.
	public static bool IsOpen { get; private set; }

	// Settings uses this to bring the guide back for the next match.
	public static void ResetShown() {
		PlayerPrefs.DeleteKey(ShownKey);
		PlayerPrefs.Save();
	}

	// `parent` must be the rect the controls live in (the safe area), so the boxes line up with them.
	public static void Attach(GameObject host, RectTransform parent, Target[] targets) {
		if (AlreadyShown) return;
		ControlHintOverlay hints = host.AddComponent<ControlHintOverlay>();
		hints.root = parent;
		hints.targets = targets;
	}

	public static void AttachPreview(GameObject host, RectTransform parent, Target[] targets, System.Action onClosed) {
		ControlHintOverlay hints = host.AddComponent<ControlHintOverlay>();
		hints.root = parent;
		hints.targets = targets;
		hints.preview = true;
		hints.closed = onClosed;
	}

	private void Update() {
		if (done) return;

		if (overlay == null) {
			MatchManager match = MatchManager.Instance;
			bool matchOn = match != null && (match.IsCountingDown || match.IsPlaying);
			if (!preview && (!matchOn || MobileControls.IsEditing)) return;
			Open();
			return;
		}

		float open = Time.unscaledTime - openedAt;
		bool pressed = open > IgnoreInputSeconds && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
		if (pressed || open > AutoCloseSeconds) Close();
	}

	private void Open() {
		openedAt = Time.unscaledTime;
		IsOpen = true;
		BackButton.Register(this, 400, () => overlay != null && !done, Close);
		bool pc = !Application.isMobilePlatform;

		RectTransform rect = PixelUI.NewRect(root, "ControlHints");
		PixelUI.Stretch(rect);
		rect.SetAsLastSibling();
		overlay = rect.gameObject;

		// Its own canvas above the match HUD, so the countdown, timer and tips do not print over the guide.
		Canvas canvas = overlay.AddComponent<Canvas>();
		canvas.overrideSorting = true;
		Canvas controlsCanvas = root.GetComponentInParent<Canvas>();
		canvas.sortingOrder = (controlsCanvas != null ? controlsCanvas.rootCanvas.sortingOrder : 90) + OrderAboveControls;
		overlay.AddComponent<GraphicRaycaster>();

		// The dim catches the tap that closes the guide.
		Image dim = PixelUI.Fill(rect, "Dim", new Color(0f, 0f, 0f, 0.6f));
		Button closeButton = dim.gameObject.AddComponent<Button>();
		closeButton.transition = Selectable.Transition.None;
		PixelUI.DisableNavigation(closeButton);
		closeButton.onClick.AddListener(() => {
			if (Time.unscaledTime - openedAt > IgnoreInputSeconds) Close();
		});

		// Numbered boxes on the controls.
		int number = 0;
		foreach (Target target in targets) {
			number++;
			if (target.rect == null || !target.rect.gameObject.activeInHierarchy) continue;
			MarkControl(rect, target.rect, number);
		}

		// The panel that explains the numbers.
		float height = 110f + targets.Length * RowHeight + 80f;
		RectTransform panel = PixelUI.Window(rect, "HintPanel", "CONTROLS", new Vector2(PanelWidth, height), PixelUI.Yellow);
		panel.anchoredPosition = new Vector2(0f, 60f);
		panel.GetComponent<Image>().raycastTarget = false;

		for (int i = 0; i < targets.Length; i++) {
			AddRow(panel, i, targets[i], pc);
		}

		Image footer = PixelUI.PixelText(panel, pc ? "CLICK OR PRESS ANY KEY" : preview ? "TAP ANYWHERE TO CLOSE" : "TAP ANYWHERE TO PLAY", 3f, PixelUI.Muted);
		PixelUI.Place(footer.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 26f), footer.rectTransform.sizeDelta);
		footer.rectTransform.pivot = new Vector2(0.5f, 0f);
	}

	// One line of the panel: number badge, name, what it does, and the key on PC.
	private static void AddRow(RectTransform panel, int index, Target target, bool pc) {
		float y = -116f - index * RowHeight;

		Image badge = Badge(panel, index + 1);
		PixelUI.Place(badge.rectTransform, new Vector2(0f, 1f), new Vector2(36f, y - (RowHeight - BadgeSize) / 2f), new Vector2(BadgeSize, BadgeSize));

		Image title = PixelUI.PixelText(panel, target.title, 4f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(140f, y - (RowHeight - title.rectTransform.sizeDelta.y) / 2f),
			title.rectTransform.sizeDelta);

		bool showKey = pc && !string.IsNullOrEmpty(target.key);
		float textWidth = PanelWidth - 320f - (showKey ? 150f : 40f);
		TextMeshProUGUI text = PixelUI.Label(panel, target.text, 26f, PixelUI.Text, TextAlignmentOptions.Left);
		PixelUI.Place(text.rectTransform, new Vector2(0f, 1f), new Vector2(320f, y - 8f), new Vector2(textWidth, RowHeight - 16f));

		if (showKey) {
			Image key = PixelUI.Frame(panel, "Key", PixelUI.PanelLight, PixelUI.Border);
			PixelUI.Place(key.rectTransform, new Vector2(1f, 1f), new Vector2(-36f, y - 22f), new Vector2(120f, 60f));
			key.raycastTarget = false;
			Image label = PixelUI.PixelText(key.rectTransform, target.key, 3f, PixelUI.Cyan);
			PixelUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, label.rectTransform.sizeDelta);
			label.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		}
	}

	// A blinking box around a control with its number in the top-left corner.
	private static void MarkControl(RectTransform space, RectTransform control, int number) {
		Rect area = LocalRect(space, control);
		area = Rect.MinMaxRect(area.xMin - 10f, area.yMin - 10f, area.xMax + 10f, area.yMax + 10f);

		Image box = PixelUI.Frame(space, "HintBox", Color.clear, PixelUI.Yellow);
		PixelUI.Place(box.rectTransform, new Vector2(0.5f, 0.5f), area.center, area.size);
		box.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		box.raycastTarget = false;
		box.gameObject.AddComponent<HintBlink>();

		Image badge = Badge(space, number);
		PixelUI.Place(badge.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(area.xMin, area.yMax), new Vector2(BadgeSize, BadgeSize));
		badge.rectTransform.pivot = new Vector2(0.5f, 0.5f);
	}

	// A dark square with a big bright number, readable on top of any control colour.
	private static Image Badge(RectTransform parent, int number) {
		Image badge = PixelUI.Frame(parent, $"Badge{number}", PixelUI.Edge, PixelUI.Yellow);
		badge.raycastTarget = false;
		Image digit = PixelUI.PixelText(badge.rectTransform, number.ToString(), 7f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(digit.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, digit.rectTransform.sizeDelta);
		digit.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		return badge;
	}

	// A rect's area in `space`'s local coordinates (centre origin, since `space` is pivoted in the middle).
	private static Rect LocalRect(RectTransform space, RectTransform rect) {
		Vector3[] corners = new Vector3[4];
		rect.GetWorldCorners(corners);
		Vector2 min = space.InverseTransformPoint(corners[0]);
		Vector2 max = space.InverseTransformPoint(corners[2]);
		return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
	}

	private void OnDestroy() {
		if (overlay != null) IsOpen = false;
	}

	private void Close() {
		done = true;
		IsOpen = false;
		PlayerPrefs.SetInt(ShownKey, 1);
		PlayerPrefs.Save();
		if (overlay != null) Destroy(overlay);
		Destroy(this);
		closed?.Invoke();
	}
}

// Slowly pulses an image so the eye finds it.
public class HintBlink : MonoBehaviour {
	private Image image;

	private void Awake() {
		image = GetComponent<Image>();
	}

	private void Update() {
		float alpha = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 4f));
		image.color = new Color(1f, 1f, 1f, alpha);
	}
}
