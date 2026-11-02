using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A short "how to play" in five pages, opened with TUTORIAL on the title screen.
public class TutorialPanel : MonoBehaviour {
	private const int SortingOrder = 260;

	private struct Page {
		public string title;
		public string body;
		public string bodyVi;
		public PowerUpType[] icons; // item icons shown above the text (none for most pages)
		public bool showShip;
	}

	private static readonly Page[] Pages = {
		new Page {
			title = "FLY WITH RECOIL",
			showShip = true,
			body = "Your ship has no engine. Every shot pushes it the opposite way.\n\n" +
				"Shoot <color=#ffd166>behind</color> you to fly forward, and shoot at a wall to brake before you hit it.",
			bodyVi = "Tàu của bạn không có động cơ. Mỗi phát bắn đẩy tàu theo hướng ngược lại.\n\n" +
				"Bắn <color=#ffd166>ra sau</color> để bay tới, và bắn vào tường để hãm lại trước khi đâm vào."
		},
		new Page {
			title = "CONTROLS",
			body = "<color=#4fc3e6>Phone</color>: the left joystick aims, FIRE shoots, DASH and POWER are on the right.\n" +
				"<color=#4fc3e6>PC</color>: W A S D aim, Enter fires, Space dashes, ' uses your item.\n\n" +
				"You carry <color=#ffd166>5 bullets</color>; one comes back every 0.8 seconds. MENU > CONTROLS LAYOUT lets you move the buttons.",
			bodyVi = "<color=#4fc3e6>Điện thoại</color>: joystick bên trái để ngắm, BẮN để bắn, LƯỚT và DÙNG ở bên phải.\n" +
				"<color=#4fc3e6>PC</color>: W A S D để ngắm, Enter để bắn, Space để lướt, ' để dùng vật phẩm.\n\n" +
				"Bạn mang <color=#ffd166>5 viên đạn</color>; cứ 0,8 giây hồi một viên. MENU > BỐ CỤC NÚT để di chuyển các nút."
		},
		new Page {
			title = "DASH",
			body = "<color=#ffd166>Hold and drag</color> DASH: an arrow shows where you will go. Let go to shoot straight there. " +
				"A <color=#ffd166>tap</color> dashes the way you face.\n\n" +
				"Dashing into an enemy hurts them. Walls stop the dash. Each dash uses a third of the bar under your health.",
			bodyVi = "<color=#ffd166>Giữ và kéo</color> nút LƯỚT: mũi tên cho biết bạn sẽ lao tới đâu. Thả tay để lao thẳng tới đó. " +
				"<color=#ffd166>Chạm</color> để lao theo hướng mũi tàu.\n\n" +
				"Lao trúng kẻ địch sẽ gây sát thương. Tường làm cú lướt dừng lại. Mỗi lần lướt tốn một phần ba thanh dưới máu."
		},
		new Page {
			title = "ITEMS",
			icons = new[] { PowerUpType.Missile, PowerUpType.Lazer, PowerUpType.SpreadShot, PowerUpType.BlackHole, PowerUpType.Shockwave, PowerUpType.Shield, PowerUpType.Repair },
			body = "Fly over an item to pick it up. You hold one at a time, and the POWER button shows which.\n\n" +
				"Press POWER to use it. Open POWER-UPS in the lobby to see what each one does.",
			bodyVi = "Bay qua vật phẩm để nhặt. Mỗi lúc chỉ giữ một món, nút DÙNG cho biết đó là món gì.\n\n" +
				"Bấm DÙNG để sử dụng. Mở VẬT PHẨM ở sảnh để xem công dụng từng món."
		},
		new Page {
			title = "GAME MODES",
			body = "<color=#4fc3e6>QUICK MATCH</color>: 30 to 120 seconds, 3 health, respawn after 3 seconds. Most kills wins.\n\n" +
				"<color=#ff9a2e>CLASSIC</color>: 1 hull. A destroyed ship ejects its pilot, who rebuilds the ship after 4 seconds. " +
				"Only pilot kills score. Last pilot standing wins the round; first to 5 points wins the match.",
			bodyVi = "<color=#4fc3e6>TRẬN NHANH</color>: 30 đến 120 giây, 3 máu, hồi sinh sau 3 giây. Hạ nhiều nhất thì thắng.\n\n" +
				"<color=#ff9a2e>CỔ ĐIỂN</color>: 1 vỏ. Tàu bị phá thì phi công bật ra, sau 4 giây sẽ dựng lại tàu. " +
				"Chỉ hạ phi công mới tính điểm. Phi công cuối cùng thắng vòng; ai đủ 5 điểm trước thì thắng trận."
		},
	};

	private static TutorialPanel instance;

	private GameObject window;
	private Image title;
	private TextMeshProUGUI body;
	private RectTransform iconRow;
	private Image shipImage;
	private Image pageLabel;
	private PixelButton previous;
	private PixelButton next;
	private int page;

	public static void Show() {
		if (instance == null) instance = new GameObject("TutorialPanel").AddComponent<TutorialPanel>();
		instance.window.SetActive(true);
		instance.ShowPage(0);
	}

	private void Awake() {
		RectTransform screen = PixelUI.CreateScreen(transform, "TutorialCanvas", SortingOrder);
		window = screen.parent.gameObject;
		BackButton.Register(this, SortingOrder, () => window.activeSelf, () => window.SetActive(false));
		PixelUI.Fill(screen.parent, "Dim", PixelUI.Dim).transform.SetAsFirstSibling();

		RectTransform panel = PixelUI.Window(screen, "TutorialWindow", "HOW TO PLAY", new Vector2(1240f, 800f), PixelUI.Green);

		title = PixelUI.PixelText(panel, "TITLE", 7f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -130f), title.rectTransform.sizeDelta);

		shipImage = PixelUI.NewRect(panel, "Ship").gameObject.AddComponent<Image>();
		shipImage.sprite = ShipSkins.Get(ShipSkins.SelectedIndex);
		shipImage.preserveAspect = true;
		shipImage.raycastTarget = false;
		PixelUI.Place(shipImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -230f), new Vector2(140f, 140f));

		iconRow = PixelUI.NewRect(panel, "Icons");
		PixelUI.Place(iconRow, new Vector2(0.5f, 1f), new Vector2(0f, -240f), new Vector2(1000f, 110f));

		body = PixelUI.Label(panel, string.Empty, 34f, PixelUI.Text, TextAlignmentOptions.Top);
		PixelUI.Place(body.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -390f), new Vector2(1080f, 260f));

		previous = PixelUI.Button(panel, "BACK", new Vector2(260f, 90f), PixelUI.PanelLight, () => ShowPage(page - 1), 5f);
		PixelUI.Place(previous.Rect, new Vector2(0f, 0f), new Vector2(40f, 36f), new Vector2(260f, 90f));
		next = PixelUI.Button(panel, "NEXT", new Vector2(260f, 90f), PixelUI.Green, NextOrClose, 5f);
		PixelUI.Place(next.Rect, new Vector2(1f, 0f), new Vector2(-40f, 36f), new Vector2(260f, 90f));

		pageLabel = PixelUI.PixelText(panel, "1/5", 5f, PixelUI.Muted);
		PixelUI.Place(pageLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 56f), pageLabel.rectTransform.sizeDelta);
		pageLabel.rectTransform.pivot = new Vector2(0.5f, 0f);
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	private void NextOrClose() {
		if (page >= Pages.Length - 1) window.SetActive(false);
		else ShowPage(page + 1);
	}

	private void ShowPage(int index) {
		page = Mathf.Clamp(index, 0, Pages.Length - 1);
		Page current = Pages[page];

		PixelUI.SetPixelText(title, current.title, 7f, PixelUI.Yellow, PixelUI.Orange);
		body.text = Loc.IsVietnamese && !string.IsNullOrEmpty(current.bodyVi) ? current.bodyVi : current.body;
		shipImage.gameObject.SetActive(current.showShip);
		shipImage.sprite = ShipSkins.Get(ShipSkins.SelectedIndex);

		PixelUI.Clear(iconRow);
		if (current.icons != null) {
			float spacing = 140f;
			for (int i = 0; i < current.icons.Length; i++) {
				Image pad = PixelUI.Frame(iconRow, "Pad", PixelUI.Edge, PixelUI.Border);
				pad.raycastTarget = false;
				PixelUI.Place(pad.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (current.icons.Length - 1) / 2f) * spacing, 0f),
					new Vector2(100f, 100f));
				pad.rectTransform.pivot = new Vector2(0.5f, 0.5f);
				Image icon = PixelUI.NewRect(pad.rectTransform, "Icon").gameObject.AddComponent<Image>();
				icon.sprite = ItemIcons.Get(current.icons[i]);
				icon.preserveAspect = true;
				icon.raycastTarget = false;
				PixelUI.Stretch(icon.rectTransform, 14f);
			}
		}

		previous.SetInteractable(page > 0);
		next.SetLabel(page >= Pages.Length - 1 ? "DONE" : "NEXT");
		PixelUI.SetPixelText(pageLabel, $"{page + 1}/{Pages.Length}", 5f, PixelUI.Muted, PixelUI.Muted);
	}
}
