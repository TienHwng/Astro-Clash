using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Every item in the game as a card: icon, name and one short line on what it does.
// Opened from the lobby's loadout panel and from the in-match menu.
// Two columns of large cards instead of a dense list, so it reads at phone size.
public class PowerUpGuideMenu : MonoBehaviour {
	private const int SortingOrder = 250;

	private const float CardWidth = 720f;
	private const float CardHeight = 150f;
	private const float CardGap = 16f;
	private const float GridTop = -128f;
	private const int Columns = 2;

	private struct Entry {
		public PowerUpType type;
		public string name;
		public string description;
		public string descriptionVi;
	}

	// The numbers come from ItemSystem so this text stays right when the balance changes.
	private static readonly Entry[] Entries = {
		new Entry {
			type = PowerUpType.Missile,
			name = "Homing Missile",
			description = $"Turns slowly toward an enemy ahead. {ItemSystem.MissileDamage} damage.",
			descriptionVi = $"Bay vòng chậm, bám theo địch phía trước. {ItemSystem.MissileDamage} sát thương."
		},
		new Entry {
			type = PowerUpType.Lazer,
			name = "Laser",
			description = $"Instant beam across the map; walls stop it. {ItemSystem.LaserDamage} damage.",
			descriptionVi = $"Tia bắn tức thì dọc bản đồ, bị tường chặn lại. {ItemSystem.LaserDamage} sát thương."
		},
		new Entry {
			type = PowerUpType.Shockwave,
			name = "Shockwave",
			description = $"Knocks nearby enemies away and wipes out their shots. {ItemSystem.ShockwaveDamage} damage.",
			descriptionVi = $"Hất văng địch ở gần và xoá đạn của chúng. {ItemSystem.ShockwaveDamage} sát thương."
		},
		new Entry {
			type = PowerUpType.SpreadShot,
			name = "Spread Shot",
			description = $"{ItemSystem.SpreadBullets} bullets in a fan and a huge kick back. No ammo used.",
			descriptionVi = $"Bắn {ItemSystem.SpreadBullets} viên toả hình quạt, giật lùi rất mạnh. Không tốn đạn."
		},
		new Entry {
			type = PowerUpType.BlackHole,
			name = "Black Hole",
			description = $"Pulls enemies in for {ItemSystem.BlackHoleSeconds:0} s; the core deals {ItemSystem.BlackHoleDamage} damage.",
			descriptionVi = $"Hút địch trong {ItemSystem.BlackHoleSeconds:0} giây; chạm vào lõi mất {ItemSystem.BlackHoleDamage} máu."
		},
		new Entry {
			type = PowerUpType.Shield,
			name = "Shield",
			description = "Blocks the next hit of any kind, then breaks.",
			descriptionVi = "Chặn hoàn toàn đòn đánh kế tiếp, rồi vỡ."
		},
		new Entry {
			type = PowerUpType.Repair,
			name = "Repair Kit",
			description = "Restores 1 health. Not found in Classic.",
			descriptionVi = "Hồi 1 máu. Không có ở chế độ Cổ điển."
		},
	};

	private static PowerUpGuideMenu instance;

	private GameObject window;

	public static void Show() {
		if (instance == null) instance = new GameObject("PowerUpGuideMenu").AddComponent<PowerUpGuideMenu>();
		instance.window.SetActive(true);
	}

	private void Awake() {
		Build();
		BackButton.Register(this, SortingOrder, () => window.activeSelf, () => window.SetActive(false));
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "PowerUpGuideCanvas", SortingOrder);
		window = screen.parent.gameObject;
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();

		int rows = (Entries.Length + Columns - 1) / Columns;
		float width = Columns * CardWidth + (Columns - 1) * CardGap + 80f;
		float height = -GridTop + rows * (CardHeight + CardGap) + 190f;
		RectTransform panel = PixelUI.Window(screen, "GuideWindow", "POWER-UPS", new Vector2(width, height), PixelUI.Purple);

		for (int i = 0; i < Entries.Length; i++) {
			int column = i % Columns;
			int row = i / Columns;
			float x = (column - (Columns - 1) / 2f) * (CardWidth + CardGap);
			float top = GridTop - row * (CardHeight + CardGap);
			BuildCard(panel, Entries[i], x, top);
		}

		TextMeshProUGUI hint = PixelUI.Label(panel, "Fly over an item to take it. Tap POWER to use it; drag POWER to aim.",
			28f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 132f), new Vector2(width - 80f, 44f));

		PixelButton done = PixelUI.Button(panel, "DONE", new Vector2(300f, 90f), PixelUI.Blue, () => window.SetActive(false), 5f);
		PixelUI.Place(done.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(300f, 90f));
	}

	// One card: the icon on a dark pad, the name in pixel font, and one short line underneath.
	private static void BuildCard(RectTransform parent, Entry entry, float x, float top) {
		Image card = PixelUI.Frame(parent, entry.name + "Card", PixelUI.PanelLight, PixelUI.Border);
		PixelUI.Place(card.rectTransform, new Vector2(0.5f, 1f), new Vector2(x, top), new Vector2(CardWidth, CardHeight));
		card.raycastTarget = false;
		RectTransform rect = card.rectTransform;

		Image pad = PixelUI.Frame(rect, "Pad", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(pad.rectTransform, new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(112f, 112f));
		pad.rectTransform.pivot = new Vector2(0f, 0.5f);
		Image icon = PixelUI.NewRect(pad.rectTransform, "Icon").gameObject.AddComponent<Image>();
		icon.sprite = ItemIcons.Get(entry.type);
		icon.preserveAspect = true;
		icon.raycastTarget = false;
		PixelUI.Stretch(icon.rectTransform, 14f);

		const float textLeft = 150f;
		float textWidth = CardWidth - textLeft - 20f;
		// The name's letters always start 40 below the card top; Vietnamese accents use the space above them.
		Image name = PixelUI.PixelText(rect, entry.name, 4.5f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.SetPixelTextFit(name, entry.name, 4.5f, textWidth, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.PlaceByLetters(name, entry.name, textLeft, 40f);

		TextMeshProUGUI description = PixelUI.Label(rect, Loc.Pick(entry.description, entry.descriptionVi), 26f, PixelUI.Text,
			TextAlignmentOptions.TopLeft);
		PixelUI.Place(description.rectTransform, new Vector2(0f, 1f), new Vector2(textLeft, -80f), new Vector2(textWidth, CardHeight - 88f));
	}
}
