using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Map picker: one card per map with a pixel preview of its layout. Opened from the lobby's loadout panel.
public class MapSelectMenu : MonoBehaviour {
	private const int SortingOrder = 250;
	private const float PreviewScale = 9f;

	private static MapSelectMenu instance;

	private Image[] cardFrames;
	private Action<MapCatalog.MapInfo> onPicked;

	// Opens the picker. `picked` runs when the player chooses a map (the choice is already saved).
	public static void Show(Action<MapCatalog.MapInfo> picked) {
		if (instance == null) instance = new GameObject("MapSelectMenu").AddComponent<MapSelectMenu>();
		instance.onPicked = picked;
		instance.gameObject.SetActive(true);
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
		RectTransform screen = PixelUI.CreateScreen(transform, "MapSelectCanvas", SortingOrder);
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();

		int count = MapCatalog.Maps.Length;
		const float cardWidth = 520f;
		const float cardSpacing = 40f;
		float windowWidth = Mathf.Max(900f, count * cardWidth + (count + 1) * cardSpacing);
		RectTransform window = PixelUI.Window(screen, "MapWindow", "CHOOSE MAP", new Vector2(windowWidth, 760f), PixelUI.Orange);

		cardFrames = new Image[count];
		for (int i = 0; i < count; i++) {
			int index = i;
			MapCatalog.MapInfo map = MapCatalog.Maps[i];
			float x = (i - (count - 1) / 2f) * (cardWidth + cardSpacing);

			Image card = PixelUI.Frame(window, map.displayName + "Card", PixelUI.PanelLight, PixelUI.Border);
			PixelUI.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 10f), new Vector2(cardWidth, 500f));
			Button button = card.gameObject.AddComponent<Button>();
			button.transition = Selectable.Transition.None;
			PixelUI.DisableNavigation(button);
			button.onClick.AddListener(() => Select(index));
			cardFrames[i] = card;

			Image preview = PixelUI.NewRect(card.rectTransform, "Preview").gameObject.AddComponent<Image>();
			preview.sprite = MapCatalog.CreatePreview(map);
			preview.raycastTarget = false;
			Vector2 previewSize = new Vector2(map.preview[0].Length, map.preview.Length) * PreviewScale;
			PixelUI.Place(preview.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -30f), previewSize);

			Image name = PixelUI.PixelText(card.rectTransform, map.displayName, 5f, map.accent, Color.Lerp(map.accent, Color.white, 0.4f));
			PixelUI.Place(name.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -60f - previewSize.y), name.rectTransform.sizeDelta);

			TextMeshProUGUI description = PixelUI.Label(card.rectTransform, map.description, 25f, PixelUI.Muted, TextAlignmentOptions.Top);
			PixelUI.Place(description.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(cardWidth - 60f, 110f));
		}

		PixelButton done = PixelUI.Button(window, "DONE", new Vector2(300f, 90f), PixelUI.Blue, () => gameObject.SetActive(false), 5f);
		PixelUI.Place(done.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(300f, 90f));
	}

	private void Select(int index) {
		MapCatalog.SelectedIndex = index;
		Refresh();
		onPicked?.Invoke(MapCatalog.Selected);
	}

	private void Refresh() {
		for (int i = 0; i < cardFrames.Length; i++) {
			bool selected = i == MapCatalog.SelectedIndex;
			PixelUI.ApplyFrame(cardFrames[i], selected ? Color.Lerp(PixelUI.PanelLight, MapCatalog.Maps[i].accent, 0.25f) : PixelUI.PanelLight,
				selected ? MapCatalog.Maps[i].accent : PixelUI.Border);
		}
	}
}
