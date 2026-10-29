using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A list of every item in the game with its icon and a short description.
// Opened from the lobby's loadout panel and from the toolbar in the test scenes.
public class PowerUpGuideMenu : MonoBehaviour {
	private const int SortingOrder = 250;
	private const float RowHeight = 104f;
	// The list is drawn smaller than its design size so it does not fill the whole screen.
	private const float WindowScale = 0.8f;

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
			description = $"Fires a missile that turns slowly toward an enemy in front of it and deals {ItemSystem.MissileDamage} damage. Turn hard or get behind it to dodge.",
			descriptionVi = $"Bắn một tên lửa rẽ chậm về phía kẻ địch trước mặt, gây {ItemSystem.MissileDamage} sát thương. Rẽ gắt hoặc vòng ra sau nó để né."
		},
		new Entry {
			type = PowerUpType.Lazer,
			name = "Laser",
			description = $"Fires an instant beam forward. It stops at walls and hits the first enemy in line for {ItemSystem.LaserDamage} damage.",
			descriptionVi = $"Bắn tia laser tức thì ra phía trước. Tia dừng ở tường và trúng kẻ địch đầu tiên, gây {ItemSystem.LaserDamage} sát thương."
		},
		new Entry {
			type = PowerUpType.Shockwave,
			name = "Shockwave",
			description = $"A blast of force around your ship: knocks enemies away and wipes out their bullets and missiles nearby. Enemies right next to you take {ItemSystem.ShockwaveDamage} damage, so dash in first.",
			descriptionVi = $"Một luồng lực quanh tàu: hất văng kẻ địch và xoá đạn, tên lửa của chúng ở gần. Kẻ địch sát bên bạn mất {ItemSystem.ShockwaveDamage} máu, nên hãy lướt tới gần trước."
		},
		new Entry {
			type = PowerUpType.SpreadShot,
			name = "Spread Shot",
			description = $"Fires {ItemSystem.SpreadBullets} bullets in a fan without using ammo. The huge recoil throws your ship backwards. Drag POWER to aim.",
			descriptionVi = $"Bắn {ItemSystem.SpreadBullets} viên đạn hình quạt, không tốn đạn. Lực giật cực mạnh hất tàu bạn bay lùi. Kéo DÙNG để ngắm."
		},
		new Entry {
			type = PowerUpType.BlackHole,
			name = "Black Hole",
			description = $"Throws a black hole ahead that pulls enemies in for {ItemSystem.BlackHoleSeconds:0} seconds. Each one that reaches the core takes {ItemSystem.BlackHoleDamage} damage. Drag POWER to aim.",
			descriptionVi = $"Ném một hố đen ra trước, hút kẻ địch trong {ItemSystem.BlackHoleSeconds:0} giây. Ai bị hút vào lõi mất {ItemSystem.BlackHoleDamage} máu. Kéo DÙNG để ngắm."
		},
		new Entry {
			type = PowerUpType.Shield,
			name = "Shield",
			description = "Blocks the next hit completely, then breaks. Works against bullets, missiles, lasers, mines and dashes. With a shield already up, pressing POWER throws it away.",
			descriptionVi = "Chặn hoàn toàn đòn trúng kế tiếp rồi vỡ. Chặn được đạn, tên lửa, laser, mìn và cú lướt. Nếu đang có khiên, bấm DÙNG sẽ vứt nó đi."
		},
		new Entry {
			type = PowerUpType.Repair,
			name = "Repair Kit",
			description = "Restores 1 health. At full health, pressing POWER throws it away. Not found in Rounds mode (1 hull only).",
			descriptionVi = "Hồi 1 máu. Khi đầy máu, bấm DÙNG sẽ vứt nó đi. Không có trong chế độ Theo vòng (chỉ 1 vỏ)."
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

		float height = 140f + Entries.Length * RowHeight + 170f;
		RectTransform panel = PixelUI.Window(screen, "GuideWindow", "POWER-UPS", new Vector2(1300f, height), PixelUI.Purple);
		panel.localScale = Vector3.one * WindowScale;

		for (int i = 0; i < Entries.Length; i++) {
			BuildRow(panel, Entries[i], -130f - i * RowHeight);
		}

		TextMeshProUGUI hint = PixelUI.Label(panel,
			"Pick items up on the map. You can hold one at a time. Press POWER to use it; drag it to aim the ones that fly.",
			26f, PixelUI.Yellow, TextAlignmentOptions.Center);
		PixelUI.Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(1200f, 40f));

		PixelButton done = PixelUI.Button(panel, "DONE", new Vector2(300f, 90f), PixelUI.Blue, () => window.SetActive(false), 5f);
		PixelUI.Place(done.Rect, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(300f, 90f));
	}

	// One row: icon on a small pad, pixel-font name, and the description underneath.
	private static void BuildRow(RectTransform parent, Entry entry, float top) {
		Image pad = PixelUI.Frame(parent, entry.name + "Pad", PixelUI.Edge, PixelUI.Border);
		PixelUI.Place(pad.rectTransform, new Vector2(0f, 1f), new Vector2(50f, top), new Vector2(88f, 88f));
		Image icon = PixelUI.NewRect(pad.rectTransform, "Icon").gameObject.AddComponent<Image>();
		icon.sprite = ItemIcons.Get(entry.type);
		icon.preserveAspect = true;
		icon.raycastTarget = false;
		PixelUI.Stretch(icon.rectTransform, 12f);

		Image name = PixelUI.PixelText(parent, entry.name, 4f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(165f, top - 4f), name.rectTransform.sizeDelta);

		TextMeshProUGUI description = PixelUI.Label(parent, Loc.Pick(entry.description, entry.descriptionVi), 25f, PixelUI.Text, TextAlignmentOptions.TopLeft);
		PixelUI.Place(description.rectTransform, new Vector2(0f, 1f), new Vector2(165f, top - 52f), new Vector2(1080f, 56f));
	}
}
