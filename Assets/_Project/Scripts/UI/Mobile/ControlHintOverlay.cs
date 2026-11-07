using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// A one-time guide over the on-screen controls for a new player. The screen dims, each control gets a blinking
// yellow box with a number on the same corner for every control on its side, and one panel explains the numbers.
// The panel goes in the free space between the controls (a little smaller if it has to), so moved controls
// (LAYOUT), bigger buttons and narrow screens do not end up underneath it.
// Shown when the first match starts (during the countdown); a tap, any key, or a few seconds close it.
public class ControlHintOverlay : MonoBehaviour {
	private const string ShownKey = "Hints.ControlsShown";
	private const float AutoCloseSeconds = 12f;
	private const float IgnoreInputSeconds = 0.5f; // so a key held from the menu does not close it at once

	private const int OrderAboveControls = 60; // in a match: 90 + 60, above the match HUD (100)
	private const float PanelWidth = 820f;
	private const float RowHeight = 104f;
	private const float BadgeSize = 80f;
	private const float RowTextLeft = 300f;

	private const float BoxPadding = 10f;      // the blinking box is this much bigger than the control
	private const float BadgeTolerance = 8f;   // a number may touch another control's box by this much
	private const float PanelGap = 16f;        // kept clear between the panel and anything marked
	private const float ScreenMargin = 24f;
	private const float MinPanelScale = 0.75f;
	private const float PlacementStep = 10f;
	private static readonly Vector2 PreferredPanelCentre = new Vector2(0f, 40f);

	public struct Target {
		public RectTransform rect;
		public string title;
		public string text;
	}

	private RectTransform root;
	private Target[] targets;
	private GameObject overlay;
	private RectTransform space;
	private RectTransform panel;
	private Vector2 panelSize;
	private readonly List<(Image box, Image badge)> marks = new List<(Image, Image)>();
	private int appliedLayout;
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
	// `onClosed` runs when the guide is closed (Settings uses it to come back).
	public static void Attach(GameObject host, RectTransform parent, Target[] targets, System.Action onClosed = null) {
		if (AlreadyShown) return;
		ControlHintOverlay hints = host.AddComponent<ControlHintOverlay>();
		hints.root = parent;
		hints.targets = targets;
		hints.closed = onClosed;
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

		// A phone often settles its screen size and safe area a moment after the guide opens, and the controls
		// move with them; follow, so the boxes stay on the controls.
		if (LayoutKey() != appliedLayout) Layout();

		float open = Time.unscaledTime - openedAt;
		bool pressed = false;
#if UNITY_EDITOR
		pressed = open > IgnoreInputSeconds && Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame; // test key
#endif
		if (pressed || open > AutoCloseSeconds) Close();
	}

	private void Open() {
		openedAt = Time.unscaledTime;
		IsOpen = true;
		BackButton.Register(this, 400, () => overlay != null && !done, Close);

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

		// Numbered boxes on the controls, and the panel that explains the numbers. Where they go is worked
		// out in Layout.
		space = rect;
		for (int i = 0; i < targets.Length; i++) {
			marks.Add(MarkControl(rect, i + 1));
		}
		float height = 110f + targets.Length * RowHeight + 80f;
		panelSize = new Vector2(PanelWidth, height);
		panel = PixelUI.Window(rect, "HintPanel", "CONTROLS", panelSize, PixelUI.Yellow);
		panel.GetComponent<Image>().raycastTarget = false;

		for (int i = 0; i < targets.Length; i++) {
			AddRow(panel, i, targets[i]);
		}

		Image footer = PixelUI.PixelText(panel, preview ? "TAP ANYWHERE TO CLOSE" : "TAP ANYWHERE TO PLAY", 3f, PixelUI.Muted);
		PixelUI.Place(footer.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 26f), footer.rectTransform.sizeDelta);
		footer.rectTransform.pivot = new Vector2(0.5f, 0f);

		Layout();
	}

	// Puts each box around its control, its number on a corner, and the panel in the free space between them.
	// Everything the boxes and numbers cover, plus parts sticking out of a control (the DASH arrows), is kept
	// clear for the panel.
	private void Layout() {
		appliedLayout = LayoutKey();
		Rect area = space.rect;
		List<int> shown = new List<int>();
		List<Rect> boxes = new List<Rect>();
		List<Rect> taken = new List<Rect>();
		for (int i = 0; i < targets.Length; i++) {
			RectTransform control = targets[i].rect;
			bool visible = control != null && control.gameObject.activeInHierarchy;
			marks[i].box.gameObject.SetActive(visible);
			marks[i].badge.gameObject.SetActive(visible);
			if (!visible) continue;
			shown.Add(i);
			boxes.Add(Grow(LocalRect(space, control), BoxPadding));
			taken.Add(LocalBounds(space, control));
		}

		Rect[] badges = BadgeSpots(boxes, area);
		for (int k = 0; k < shown.Count; k++) {
			PlaceCentred(marks[shown[k]].box.rectTransform, boxes[k]);
			PlaceCentred(marks[shown[k]].badge.rectTransform, badges[k]);
		}
		taken.AddRange(boxes);
		taken.AddRange(badges);

		PlacePanel(panelSize, area, taken, out Vector2 panelCentre, out float panelScale);
		panel.anchoredPosition = panelCentre;
		panel.localScale = Vector3.one * panelScale;
	}

	// Changes whenever the screen, the safe area or any control's place or size does.
	private int LayoutKey() {
		unchecked {
			int key = Screen.width * 31 + Screen.height;
			Rect safe = Screen.safeArea;
			key = key * 31 + Mathf.RoundToInt(safe.x) * 7 + Mathf.RoundToInt(safe.y) * 13 + Mathf.RoundToInt(safe.width) * 17 + Mathf.RoundToInt(safe.height);
			foreach (Target target in targets) {
				if (target.rect == null || !target.rect.gameObject.activeInHierarchy) {
					key = key * 31 + 1;
					continue;
				}
				Rect area = LocalRect(space, target.rect);
				key = key * 31 + Mathf.RoundToInt(area.xMin) * 7 + Mathf.RoundToInt(area.yMin) * 13 + Mathf.RoundToInt(area.width) * 17 + Mathf.RoundToInt(area.height);
			}
			return key;
		}
	}

	// One line of the panel: number badge, name, and what it does.
	private static void AddRow(RectTransform panel, int index, Target target) {
		float y = -116f - index * RowHeight;

		Image badge = Badge(panel, index + 1);
		PixelUI.Place(badge.rectTransform, new Vector2(0f, 1f), new Vector2(36f, y - (RowHeight - BadgeSize) / 2f), new Vector2(BadgeSize, BadgeSize));

		Image title = PixelUI.PixelText(panel, target.title, 4f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(140f, y - (RowHeight - title.rectTransform.sizeDelta.y) / 2f),
			title.rectTransform.sizeDelta);

		float textWidth = PanelWidth - RowTextLeft - 36f;
		TextMeshProUGUI text = PixelUI.Label(panel, target.text, 26f, PixelUI.Text, TextAlignmentOptions.Left);
		PixelUI.Place(text.rectTransform, new Vector2(0f, 1f), new Vector2(RowTextLeft, y - 8f), new Vector2(textWidth, RowHeight - 16f));

	}

	// A blinking box for a control and its number; Layout puts them in place.
	private static (Image box, Image badge) MarkControl(RectTransform space, int number) {
		Image box = PixelUI.Frame(space, "HintBox", Color.clear, PixelUI.Yellow);
		box.raycastTarget = false;
		box.gameObject.AddComponent<HintBlink>();
		Image badge = Badge(space, number);
		return (box, badge);
	}

	private static void PlaceCentred(RectTransform rect, Rect area) {
		PixelUI.Place(rect, new Vector2(0.5f, 0.5f), area.center, area.size);
	}

	// The numbers sit on a corner of their boxes, the same corner for every control on one side of the screen so
	// the guide looks tidy: the outer top corner (top-left on the left side, top-right on the right) when that
	// covers nothing, otherwise the corner that covers the least of the other controls, numbers and screen edge.
	private static Rect[] BadgeSpots(List<Rect> boxes, Rect space) {
		Rect[] result = new Rect[boxes.Count];
		List<Rect> placed = new List<Rect>();
		foreach (bool rightSide in new[] { false, true }) {
			List<int> group = new List<int>();
			for (int i = 0; i < boxes.Count; i++) {
				if (boxes[i].center.x > space.center.x == rightSide) group.Add(i);
			}
			if (group.Count == 0) continue;

			Rect[] best = null;
			float bestCovered = float.MaxValue;
			for (int corner = 0; corner < 4; corner++) {
				Rect[] spots = new Rect[group.Count];
				List<Rect> others = new List<Rect>(placed);
				float covered = 0f;
				for (int k = 0; k < group.Count; k++) {
					spots[k] = CornerSpot(boxes[group[k]], corner, rightSide);
					covered += Covered(spots[k], group[k], boxes, others, space);
					others.Add(spots[k]);
				}
				if (covered < bestCovered) {
					best = spots;
					bestCovered = covered;
					if (covered <= 0f) break;
				}
			}
			for (int k = 0; k < group.Count; k++) {
				result[group[k]] = best[k];
				placed.Add(best[k]);
			}
		}
		return result;
	}

	// 0 outer top, 1 inner top, 2 outer bottom, 3 inner bottom.
	private static Rect CornerSpot(Rect box, int corner, bool rightSide) {
		bool outer = corner % 2 == 0;
		float x = outer == rightSide ? box.xMax : box.xMin;
		float y = corner < 2 ? box.yMax : box.yMin;
		return new Rect(new Vector2(x, y) - Vector2.one * (BadgeSize / 2f), Vector2.one * BadgeSize);
	}

	// How much of the other controls, other numbers and the area off screen a number would cover.
	private static float Covered(Rect badge, int index, List<Rect> boxes, List<Rect> numbers, Rect space) {
		float covered = BadgeSize * BadgeSize - OverlapArea(badge, space);
		for (int i = 0; i < boxes.Count; i++) {
			if (i != index) covered += OverlapArea(badge, Grow(boxes[i], -BadgeTolerance));
		}
		foreach (Rect other in numbers) covered += OverlapArea(badge, other);
		return covered;
	}

	// The biggest size (down to MinPanelScale) and the spot closest to the preferred one where the panel covers
	// nothing in `taken`. If nothing fits, the preferred spot at the smallest size.
	private static void PlacePanel(Vector2 size, Rect space, List<Rect> taken, out Vector2 centre, out float scale) {
		for (scale = 1f; scale > MinPanelScale - 0.01f; scale -= 0.05f) {
			Vector2 half = size * scale / 2f;
			Vector2 min = space.min + Vector2.one * ScreenMargin + half;
			Vector2 max = space.max - Vector2.one * ScreenMargin - half;
			if (min.x > max.x || min.y > max.y) continue;

			bool found = false;
			float bestDistance = float.MaxValue;
			centre = PreferredPanelCentre;
			foreach (float x in Steps(min.x, max.x, PreferredPanelCentre.x)) {
				foreach (float y in Steps(min.y, max.y, PreferredPanelCentre.y)) {
					Vector2 candidate = new Vector2(x, y);
					float distance = (candidate - PreferredPanelCentre).sqrMagnitude;
					if (distance >= bestDistance) continue;

					Rect area = Grow(new Rect(candidate - half, half * 2f), PanelGap);
					if (OverlapsAny(area, taken)) continue;
					centre = candidate;
					bestDistance = distance;
					found = true;
				}
			}
			if (found) return;
		}

		scale = MinPanelScale;
		centre = PreferredPanelCentre;
	}

	// Evenly spaced values from `from` to `to`, plus `preferred` when it is in range so it can be picked exactly.
	private static IEnumerable<float> Steps(float from, float to, float preferred) {
		if (preferred >= from && preferred <= to) yield return preferred;
		for (float value = from; value <= to; value += PlacementStep) yield return value;
	}

	private static bool OverlapsAny(Rect area, List<Rect> rects) {
		foreach (Rect other in rects) {
			if (area.Overlaps(other)) return true;
		}
		return false;
	}

	private static float OverlapArea(Rect a, Rect b) {
		float width = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin);
		float height = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
		return width > 0f && height > 0f ? width * height : 0f;
	}

	private static Rect Grow(Rect rect, float amount) {
		return Rect.MinMaxRect(rect.xMin - amount, rect.yMin - amount, rect.xMax + amount, rect.yMax + amount);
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
	// All four corners count, so rotated parts (the down arrow beside DASH is turned 180 degrees) come out right.
	private static Rect LocalRect(RectTransform space, RectTransform rect) {
		Vector3[] corners = new Vector3[4];
		rect.GetWorldCorners(corners);
		Vector2 min = Vector2.positiveInfinity;
		Vector2 max = Vector2.negativeInfinity;
		foreach (Vector3 corner in corners) {
			Vector2 local = space.InverseTransformPoint(corner);
			min = Vector2.Min(min, local);
			max = Vector2.Max(max, local);
		}
		return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
	}

	// The area of a control and everything shown inside or beside it, in `space`'s local coordinates.
	private static Rect LocalBounds(RectTransform space, RectTransform control) {
		Rect bounds = LocalRect(space, control);
		foreach (RectTransform part in control.GetComponentsInChildren<RectTransform>()) {
			Rect area = LocalRect(space, part);
			if (area.width <= 0f || area.height <= 0f) continue; // empty holders such as the ammo pip root
			bounds = Rect.MinMaxRect(Mathf.Min(bounds.xMin, area.xMin), Mathf.Min(bounds.yMin, area.yMin),
				Mathf.Max(bounds.xMax, area.xMax), Mathf.Max(bounds.yMax, area.yMax));
		}
		return bounds;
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
