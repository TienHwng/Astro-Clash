using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// "POWER-UPS" button and a list of every item in the game with its icon and a short description.
// Built in code and added to the lobby and the test game scenes, next to the SHIP button.
public class PowerUpGuideMenu : MonoBehaviour {
	private struct Entry {
		public PowerUpType type;
		public string name;
		public string description;
	}

	// The numbers come from ItemSystem so this text stays right when the balance changes.
	private static readonly Entry[] Entries = {
		new Entry {
			type = PowerUpType.Missile,
			name = "Homing Missile",
			description = $"Fires a missile straight ahead. It then steers toward the nearest enemy and deals {ItemSystem.MissileDamage} damage."
		},
		new Entry {
			type = PowerUpType.Lazer,
			name = "Laser",
			description = $"Fires an instant beam forward. It stops at walls and hits the first enemy in line for {ItemSystem.LaserDamage} damage."
		},
		new Entry {
			type = PowerUpType.Mine,
			name = "Mine",
			description = $"Drops a mine behind your ship. It arms after {ItemSystem.MineArmSeconds:0} second and explodes for {ItemSystem.MineDamage} damage when an enemy gets close. It never hurts you."
		},
		new Entry {
			type = PowerUpType.Shield,
			name = "Shield",
			description = "Blocks the next hit completely, then breaks. Works against bullets, missiles, lasers, mines and dashes."
		},
		new Entry {
			type = PowerUpType.Repair,
			name = "Repair Kit",
			description = "Restores 1 health. It is not used up if you are already at full health."
		},
		new Entry {
			type = PowerUpType.Clone,
			name = "Clone",
			description = $"Creates a ghost copy of your ship for {ItemSystem.DecoyLifetime:0} seconds. It absorbs one hit and draws enemy missiles away from you."
		},
	};

	// How big the list card is compared with its design size (1 = full size).
	private const float CardScale = 0.75f;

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
		if (FindFirstObjectByType<PowerUpGuideMenu>() != null) return;

		new GameObject("PowerUpGuideMenu").AddComponent<PowerUpGuideMenu>();
	}

	private void Awake() {
		MatchHud.EnsureEventSystem();
		BuildUi();
	}

	private void BuildUi() {
		GameObject canvasGo = new GameObject("PowerUpGuideCanvas");
		canvasGo.transform.SetParent(transform, false);

		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 96; // above the on-screen controls (90), below the result screen (100)

		CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;
		canvasGo.AddComponent<GraphicRaycaster>();

		// Open button, top-left corner, to the right of the SHIP button.
		ShipSkinMenu.CreateButton(canvasGo.transform, "POWER-UPS", new Vector2(320f, 80f), new Vector2(0f, 1f), new Vector2(0f, 1f),
			new Vector2(300f, -40f), new Color(0.45f, 0.25f, 0.65f, 0.95f), () => panel.SetActive(true));

		// Full-screen dim layer that also blocks clicks on the menu behind it.
		panel = new GameObject("GuidePanel", typeof(RectTransform), typeof(Image));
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
		cardRect.sizeDelta = new Vector2(1400f, 960f);
		cardRect.localScale = Vector3.one * CardScale;
		card.GetComponent<Image>().color = new Color(0.06f, 0.09f, 0.16f, 0.98f);

		TextMeshProUGUI title = ShipSkinMenu.CreateText(cardRect, "POWER-UPS", 60f, new Vector2(0f, 415f), new Vector2(1000f, 90f));
		title.fontStyle = FontStyles.Bold;

		const float rowHeight = 112f;
		for (int i = 0; i < Entries.Length; i++) {
			BuildRow(cardRect, Entries[i], 295f - i * rowHeight);
		}

		TextMeshProUGUI hint = ShipSkinMenu.CreateText(cardRect,
			"Pick items up on the map. You can hold one at a time. Press the POWER button (or ' on PC) to use it.",
			28f, new Vector2(0f, -358f), new Vector2(1300f, 50f));
		hint.color = new Color(1f, 0.85f, 0.4f);

		ShipSkinMenu.CreateButton(cardRect, "DONE", new Vector2(280f, 76f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
			new Vector2(0f, -425f), new Color(0.2f, 0.5f, 0.9f, 1f), () => panel.SetActive(false));

		panel.SetActive(false);
	}

	private static void BuildRow(Transform parent, Entry entry, float y) {
		GameObject iconGo = new GameObject(entry.name + "Icon", typeof(RectTransform), typeof(Image));
		iconGo.transform.SetParent(parent, false);
		RectTransform iconRect = (RectTransform)iconGo.transform;
		iconRect.anchorMin = iconRect.anchorMax = new Vector2(0.5f, 0.5f);
		iconRect.sizeDelta = new Vector2(90f, 90f);
		iconRect.anchoredPosition = new Vector2(-600f, y);
		Image icon = iconGo.GetComponent<Image>();
		icon.sprite = ItemIcons.Get(entry.type);
		icon.preserveAspect = true;
		icon.raycastTarget = false;

		TextMeshProUGUI nameText = ShipSkinMenu.CreateText(parent, entry.name, 38f, new Vector2(70f, y + 28f), new Vector2(1200f, 44f));
		nameText.fontStyle = FontStyles.Bold;
		nameText.alignment = TextAlignmentOptions.Left;

		TextMeshProUGUI descriptionText = ShipSkinMenu.CreateText(parent, entry.description, 27f, new Vector2(70f, y - 22f), new Vector2(1200f, 64f));
		descriptionText.alignment = TextAlignmentOptions.TopLeft;
		descriptionText.color = new Color(0.8f, 0.86f, 0.95f);
	}
}
