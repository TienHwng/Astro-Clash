using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// "SHIP" button and picker for the lobby menu. Built in code and added to LobbyScene automatically,
// so no scene changes are needed. The choice is saved by ShipSkins and applied when the ship spawns.
public class ShipSkinMenu : MonoBehaviour {
	private static readonly Color SlotColor = new Color(0.12f, 0.17f, 0.27f, 1f);
	private static readonly Color SlotSelectedColor = new Color(0.2f, 0.5f, 0.9f, 1f);

	private Image[] slotBackgrounds;
	private Image preview;
	private GameObject panel;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
		TryCreate(SceneManager.GetActiveScene());
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		TryCreate(scene);
	}

	private static void TryCreate(Scene scene) {
		// The lobby, and the test scenes that have the HOST / JOIN buttons.
		bool isMenuScene = scene.name == SceneName.LobbyScene.ToString() || FindFirstObjectByType<NetworkManagerUI>() != null;
		if (!isMenuScene) return;
		if (FindFirstObjectByType<ShipSkinMenu>() != null) return;

		new GameObject("ShipSkinMenu").AddComponent<ShipSkinMenu>();
	}

	private void Awake() {
		if (ShipSkins.Count == 0) {
			Debug.LogError("ShipSkinMenu: no ship skins found. Check Assets/_Project/Resources/ShipSkins.asset.");
			return;
		}

		MatchHud.EnsureEventSystem();
		BuildUi();
		Refresh();
	}

	private void Refresh() {
		int selected = ShipSkins.SelectedIndex;
		for (int i = 0; i < slotBackgrounds.Length; i++) {
			slotBackgrounds[i].color = i == selected ? SlotSelectedColor : SlotColor;
		}
		preview.sprite = ShipSkins.Get(selected);
	}

	private void Select(int index) {
		ShipSkins.SelectedIndex = index;
		Refresh();

		// If a ship is already in play, change its look right away.
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return;
		if (nm.LocalClient.PlayerObject.TryGetComponent(out ShipNetwork ship)) ship.SetSkin(index);
	}

	private void BuildUi() {
		GameObject canvasGo = new GameObject("ShipSkinCanvas");
		canvasGo.transform.SetParent(transform, false);

		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 95; // above the on-screen controls (90), below the result screen (100)

		CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;
		canvasGo.AddComponent<GraphicRaycaster>();

		// Open button, top-left corner (the bottom-left is taken by the aim joystick in game scenes).
		CreateButton(canvasGo.transform, "SHIP", new Vector2(240f, 80f), new Vector2(0f, 1f), new Vector2(0f, 1f),
			new Vector2(40f, -40f), new Color(0.2f, 0.5f, 0.9f, 0.95f), () => panel.SetActive(true));

		// Full-screen dim layer that also blocks clicks on the menu behind it.
		panel = new GameObject("SkinPanel", typeof(RectTransform), typeof(Image));
		panel.transform.SetParent(canvasGo.transform, false);
		RectTransform panelRect = (RectTransform)panel.transform;
		panelRect.anchorMin = Vector2.zero;
		panelRect.anchorMax = Vector2.one;
		panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
		panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

		GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
		card.transform.SetParent(panelRect, false);
		RectTransform cardRect = (RectTransform)card.transform;
		cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
		cardRect.sizeDelta = new Vector2(1200f, 760f);
		card.GetComponent<Image>().color = new Color(0.06f, 0.09f, 0.16f, 0.98f);

		TextMeshProUGUI title = CreateText(cardRect, "CHOOSE YOUR SHIP", 64f, new Vector2(0f, 320f), new Vector2(1000f, 90f));
		title.fontStyle = FontStyles.Bold;

		GameObject previewGo = new GameObject("Preview", typeof(RectTransform), typeof(Image));
		previewGo.transform.SetParent(cardRect, false);
		RectTransform previewRect = (RectTransform)previewGo.transform;
		previewRect.anchorMin = previewRect.anchorMax = new Vector2(0.5f, 0.5f);
		previewRect.sizeDelta = new Vector2(260f, 260f);
		previewRect.anchoredPosition = new Vector2(0f, 120f);
		preview = previewGo.GetComponent<Image>();
		preview.preserveAspect = true;
		preview.raycastTarget = false;

		int count = ShipSkins.Count;
		const float slotSize = 150f;
		const float spacing = 175f;
		slotBackgrounds = new Image[count];
		for (int i = 0; i < count; i++) {
			int index = i;
			float x = (i - (count - 1) / 2f) * spacing;
			GameObject slot = CreateButton(cardRect, null, new Vector2(slotSize, slotSize), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
				new Vector2(x, -130f), SlotColor, () => Select(index));
			slotBackgrounds[i] = slot.GetComponent<Image>();

			GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
			iconGo.transform.SetParent(slot.transform, false);
			RectTransform iconRect = (RectTransform)iconGo.transform;
			iconRect.anchorMin = Vector2.zero;
			iconRect.anchorMax = Vector2.one;
			iconRect.offsetMin = new Vector2(15f, 15f);
			iconRect.offsetMax = new Vector2(-15f, -15f);
			Image icon = iconGo.GetComponent<Image>();
			icon.sprite = ShipSkins.Get(i);
			icon.preserveAspect = true;
			icon.raycastTarget = false;
		}

		CreateButton(cardRect, "DONE", new Vector2(300f, 90f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
			new Vector2(0f, -300f), new Color(0.2f, 0.5f, 0.9f, 1f), () => panel.SetActive(false));

		panel.SetActive(false);
	}

	internal static TextMeshProUGUI CreateText(Transform parent, string text, float size, Vector2 position, Vector2 boxSize) {
		TextMeshProUGUI label = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
		label.transform.SetParent(parent, false);
		label.text = text;
		label.fontSize = size;
		label.alignment = TextAlignmentOptions.Center;
		label.color = Color.white;
		label.raycastTarget = false;
		label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		label.rectTransform.anchoredPosition = position;
		label.rectTransform.sizeDelta = boxSize;
		return label;
	}

	internal static GameObject CreateButton(Transform parent, string text, Vector2 size, Vector2 anchor, Vector2 pivot, Vector2 position,
		Color color, UnityEngine.Events.UnityAction onClick) {
		GameObject go = new GameObject((text ?? "Slot") + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
		go.transform.SetParent(parent, false);
		RectTransform rect = (RectTransform)go.transform;
		rect.anchorMin = rect.anchorMax = anchor;
		rect.pivot = pivot;
		rect.sizeDelta = size;
		rect.anchoredPosition = position;
		go.GetComponent<Image>().color = color;
		Button button = go.GetComponent<Button>();
		button.onClick.AddListener(onClick);

		// Without this a clicked button stays selected and Enter would press it again.
		Navigation navigation = button.navigation;
		navigation.mode = Navigation.Mode.None;
		button.navigation = navigation;

		if (!string.IsNullOrEmpty(text)) {
			TextMeshProUGUI label = CreateText(rect, text, 44f, Vector2.zero, size);
			label.fontStyle = FontStyles.Bold;
		}
		return go;
	}
}
