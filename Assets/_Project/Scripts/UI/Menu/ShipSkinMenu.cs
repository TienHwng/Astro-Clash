using System;
using UnityEngine;
using UnityEngine.UI;

// Ship picker. The choice is saved by ShipSkins and applied when the ship spawns; it cannot be changed during a match.
// Opened from the lobby's loadout panel and from GameMenu in the LAN game scenes.
public class ShipSkinMenu : MonoBehaviour {
	private const int SortingOrder = 250;

	private static ShipSkinMenu instance;

	// Raised after the player picks a different ship.
	public static event Action SelectionChanged;

	private Image[] slotFrames;
	private Image preview;
	private GameObject window;

	public static void Show() {
		if (ShipSkins.Count == 0) {
			Debug.LogError("ShipSkinMenu: no ship skins found. Check Assets/_Project/Resources/ShipSkins.asset.");
			return;
		}

		if (instance == null) instance = new GameObject("ShipSkinMenu").AddComponent<ShipSkinMenu>();
		instance.window.SetActive(true);
		instance.Refresh();
	}

	private void Awake() {
		Build();
		BackButton.Register(this, SortingOrder, () => window.activeSelf, () => window.SetActive(false));
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private void Refresh() {
		int selected = ShipSkins.SelectedIndex;
		for (int i = 0; i < slotFrames.Length; i++) {
			bool isSelected = i == selected;
			PixelUI.ApplyFrame(slotFrames[i], isSelected ? Color.Lerp(PixelUI.PanelLight, PixelUI.Cyan, 0.3f) : PixelUI.PanelLight,
				isSelected ? PixelUI.Cyan : PixelUI.Border);
		}
		preview.sprite = ShipSkins.Get(selected);
	}

	private void Select(int index) {
		ShipSkins.SelectedIndex = index;
		Refresh();
		SelectionChanged?.Invoke();
	}

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "ShipSkinCanvas", SortingOrder);
		window = screen.parent.gameObject;
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();

		int count = ShipSkins.Count;
		const float slotSize = 150f;
		const float spacing = 175f;
		float width = Mathf.Max(1000f, count * spacing + 120f);
		RectTransform panel = PixelUI.Window(screen, "ShipWindow", "CHOOSE YOUR SHIP", new Vector2(width, 760f), PixelUI.Cyan);

		// Big preview on a little launch pad.
		Image pad = PixelUI.Frame(panel, "PreviewPad", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(pad.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(300f, 300f));
		preview = PixelUI.NewRect(pad.rectTransform, "Preview").gameObject.AddComponent<Image>();
		preview.preserveAspect = true;
		preview.raycastTarget = false;
		PixelUI.Stretch(preview.rectTransform, 30f);

		slotFrames = new Image[count];
		for (int i = 0; i < count; i++) {
			int index = i;
			float x = (i - (count - 1) / 2f) * spacing;

			Image slot = PixelUI.Frame(panel, $"Slot{i}", PixelUI.PanelLight, PixelUI.Border);
			PixelUI.Place(slot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, -150f), new Vector2(slotSize, slotSize));
			Button button = slot.gameObject.AddComponent<Button>();
			button.transition = Selectable.Transition.None;
			PixelUI.DisableNavigation(button);
			button.onClick.AddListener(() => Select(index));
			slotFrames[i] = slot;

			Image icon = PixelUI.NewRect(slot.rectTransform, "Icon").gameObject.AddComponent<Image>();
			icon.sprite = ShipSkins.Get(i);
			icon.preserveAspect = true;
			icon.raycastTarget = false;
			PixelUI.Stretch(icon.rectTransform, 22f);
		}

		PixelButton done = PixelUI.Button(panel, "DONE", new Vector2(300f, 90f), PixelUI.Blue, () => window.SetActive(false), 5f);
		PixelUI.Place(done.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(300f, 90f));
	}
}
