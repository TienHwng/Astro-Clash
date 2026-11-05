using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Flight School: a new player learns the game by doing it, inside a real match, instead of reading the tutorial.
// A small checklist under the health panel asks for the five things that make Astro Clash work - fly with recoil,
// dash, take an item, use it, take someone down - ticks each one off with a click and a buzz the moment it happens,
// points at the nearest item while that is the next step, and ends with fireworks. Ticks are kept between
// matches; once all five are done the checklist never shows again (Settings > SHOW CONTROL HINTS brings it back).
// It hides while the controls layout editor or the control hints are open, so it never covers the buttons.
// Everything is read on this device from numbers it already has (MatchStats, the held item, the dash state), so
// nothing goes over the network. MatchManager adds this.
public class FlightSchool : MonoBehaviour {
	private const int SortingOrder = 92;          // with the status HUD: above the on-screen controls, under the menus
	private const string StepsKey = "FlightSchool.Steps";
	private const string DoneKey = "FlightSchool.Done";
	private const int ShotsToLearn = 3;
	private const float PanelWidth = 560f;
	private const float RowHeight = 48f;
	private const float HeaderHeight = 64f;
	private const float CelebrateSeconds = 3f;

	private enum Step { Fly, Dash, Take, Use, Takedown }

	private static readonly (string en, string vi)[] StepText = {
		("Fire 3 shots: recoil moves you", "Bắn 3 phát, lực giật sẽ đẩy tàu đi"),
		("Drag DASH, let go to dash", "Kéo nút LƯỚT rồi thả tay"),
		("Fly over an item", "Nhặt một vật phẩm"),
		("Use it with POWER", "Bấm nút DÙNG để kích hoạt"),
		("Take down an enemy", "Hạ một đối thủ"),
	};

	private class Row {
		public RectTransform root;
		public Image box;
		public Image tick;
		public TextMeshProUGUI label;
		public float poppedAt = -10f;
	}

	private GameObject canvas;
	private RectTransform panel;
	private Image progress;
	private Row[] rows;
	private RectTransform banner;
	private SpriteRenderer itemArrow;

	private int steps;              // one bit per Step, saved
	private int shots;
	private int lastShots, lastKills, lastItemsUsed;
	private bool wasDashing;
	private float celebrateUntil = -1f;

	public static bool Done => PlayerPrefs.GetInt(DoneKey, 0) == 1;

	// Settings > SHOW CONTROL HINTS: start Flight School again from the first step.
	public static void ResetProgress() {
		PlayerPrefs.DeleteKey(StepsKey);
		PlayerPrefs.DeleteKey(DoneKey);
		PlayerPrefs.Save();
	}

	private void Awake() {
		if (Done) {
			enabled = false;
			return;
		}
		steps = PlayerPrefs.GetInt(StepsKey, 0);
		// Counted from now on, so numbers left over from an earlier match do not tick anything.
		lastShots = MatchStats.Shots;
		lastKills = MatchStats.Kills;
		lastItemsUsed = MatchStats.ItemsUsed;
		Build();
		Refresh();
	}

	private void OnDestroy() {
		if (itemArrow != null) Destroy(itemArrow.gameObject);
		if (canvas != null) Destroy(canvas);
	}

	private void Update() {
		MatchManager match = MatchManager.Instance;
		bool playing = match != null && match.IsPlaying && !ControlHintOverlay.IsOpen && !MobileControls.IsEditing;
		bool celebrating = Time.unscaledTime < celebrateUntil;
		panel.gameObject.SetActive(playing || celebrating);
		banner.gameObject.SetActive(celebrating);
		if (celebrateUntil > 0f && !celebrating) {
			Destroy(this); // OnDestroy removes the canvas and the arrow; the match objects stay
			return;
		}
		if (!playing || celebrateUntil > 0f) {
			ShowItemArrow(null);
			return;
		}

		Watch();
		Animate();
		ShowItemArrow(LocalShip());
	}

	// ---- Noticing each step ---------------------------------------------------------------------------------

	private void Watch() {
		// MatchStats starts again at 0 each match; count only what was added since the last frame.
		shots += Grew(MatchStats.Shots, ref lastShots);
		if (shots >= ShotsToLearn) Complete(Step.Fly);

		if (Grew(MatchStats.ItemsUsed, ref lastItemsUsed) > 0) Complete(Step.Use);
		if (Grew(MatchStats.Kills, ref lastKills) > 0) Complete(Step.Takedown);
		if (ItemSystem.GetLocalHeld() != PowerUpType.None) Complete(Step.Take);

		ShipController ship = LocalShip();
		bool dashing = ship != null && ship.abilities != null && ship.abilities.arcDash != null && ship.abilities.arcDash.IsActive;
		if (dashing && !wasDashing) Complete(Step.Dash);
		wasDashing = dashing;
	}

	private static int Grew(int value, ref int last) {
		int added = value > last ? value - last : 0;
		last = value;
		return added;
	}

	private bool IsDone(Step step) => (steps & (1 << (int)step)) != 0;

	private void Complete(Step step) {
		if (IsDone(step)) return;
		steps |= 1 << (int)step;
		PlayerPrefs.SetInt(StepsKey, steps);

		rows[(int)step].poppedAt = Time.unscaledTime;
		ScreenFx.Click();
		Haptics.Play(Haptics.Strength.Light);
		Refresh();

		if (steps == (1 << StepText.Length) - 1) {
			PlayerPrefs.SetInt(DoneKey, 1);
			celebrateUntil = Time.unscaledTime + CelebrateSeconds;
			Haptics.Play(Haptics.Strength.Heavy);
			ShowItemArrow(null);
		}
		PlayerPrefs.Save();
	}

	// The first step not done yet is the one to do now.
	private int CurrentStep() {
		for (int i = 0; i < StepText.Length; i++) {
			if (!IsDone((Step)i)) return i;
		}
		return -1;
	}

	private static ShipController LocalShip() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return null;
		return nm.LocalClient.PlayerObject.GetComponent<ShipController>();
	}

	// ---- Drawing --------------------------------------------------------------------------------------------

	private void Refresh() {
		int current = CurrentStep();
		int done = 0;
		for (int i = 0; i < rows.Length; i++) {
			bool isDone = IsDone((Step)i);
			if (isDone) done++;
			Row row = rows[i];
			row.tick.gameObject.SetActive(isDone);
			PixelUI.ApplyFrame(row.box, isDone ? PixelUI.Green : PixelUI.Edge, isDone ? PixelUI.Green : i == current ? PixelUI.Yellow : PixelUI.Border);
			row.label.color = isDone ? new Color(PixelUI.Green.r, PixelUI.Green.g, PixelUI.Green.b, 0.85f)
				: i == current ? PixelUI.Text : PixelUI.Muted;
		}
		PixelUI.SetPixelText(progress, $"{done}/{rows.Length}", 4f, PixelUI.Yellow, PixelUI.Yellow);
	}

	// A ticked row pops; the current box pulses so the eye finds it.
	private void Animate() {
		int current = CurrentStep();
		for (int i = 0; i < rows.Length; i++) {
			Row row = rows[i];
			float t = (Time.unscaledTime - row.poppedAt) / 0.35f;
			row.root.localScale = Vector3.one * (t < 1f ? 1f + 0.12f * Mathf.Sin(t * Mathf.PI) : 1f);
			if (i == current) {
				float pulse = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3f));
				row.box.color = new Color(1f, 1f, 1f, pulse);
			} else {
				row.box.color = Color.white;
			}
		}
	}

	// While "take an item" is next: a bobbing pixel arrow beside the ship pointing at the nearest item on the map.
	private readonly System.Collections.Generic.List<Vector3> pickupPositions = new System.Collections.Generic.List<Vector3>();

	private void ShowItemArrow(ShipController ship) {
		bool show = ship != null && CurrentStep() == (int)Step.Take && ItemSystem.Instance != null;
		Vector2 target = default;
		if (show) {
			ItemSystem.Instance.GetPickupPositions(pickupPositions);
			float best = float.MaxValue;
			foreach (Vector3 position in pickupPositions) {
				float distance = Vector2.Distance(position, ship.transform.position);
				if (distance < best) {
					best = distance;
					target = position;
				}
			}
			show = best < float.MaxValue && best > 2f;
		}
		if (itemArrow == null) {
			if (!show) return;
			itemArrow = new GameObject("FlightSchoolArrow").AddComponent<SpriteRenderer>();
			itemArrow.sprite = ArrowSprite();
			itemArrow.sortingOrder = 7;
		}
		itemArrow.gameObject.SetActive(show);
		if (!show) return;

		Vector2 from = ship.transform.position;
		Vector2 dir = (target - from).normalized;
		float bob = Mathf.Sin(Time.time * 6f) * 0.15f;
		itemArrow.transform.SetPositionAndRotation(from + dir * (1.8f + bob), Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg));
		itemArrow.color = PixelUI.Yellow;
	}

	private void Build() {
		RectTransform screen = PixelUI.CreateScreen(transform, "FlightSchoolCanvas", SortingOrder);
		canvas = screen.parent.gameObject;

		float height = HeaderHeight + StepText.Length * RowHeight + 16f;
		Image frame = PixelUI.Frame(screen, "FlightSchool", new Color(0.09f, 0.12f, 0.2f, 0.88f), PixelUI.Yellow);
		frame.raycastTarget = false;
		panel = frame.rectTransform;
		// Just under the health and dash panel (PlayerStatusHud: 30, -30, 160 high).
		PixelUI.Place(panel, new Vector2(0f, 1f), new Vector2(30f, -206f), new Vector2(PanelWidth, height));

		Image title = PixelUI.PixelText(panel, "FLIGHT SCHOOL", 4f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.SetPixelTextFit(title, "FLIGHT SCHOOL", 4f, PanelWidth - 140f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(20f, -20f), title.rectTransform.sizeDelta);
		progress = PixelUI.PixelText(panel, "0/5", 4f, PixelUI.Yellow);
		PixelUI.Place(progress.rectTransform, new Vector2(1f, 1f), new Vector2(-20f, -20f), progress.rectTransform.sizeDelta);
		progress.rectTransform.pivot = new Vector2(1f, 1f);

		rows = new Row[StepText.Length];
		for (int i = 0; i < StepText.Length; i++) {
			Row row = new Row();
			row.root = PixelUI.NewRect(panel, $"Step{i}");
			PixelUI.Place(row.root, new Vector2(0f, 1f), new Vector2(16f, -HeaderHeight - i * RowHeight), new Vector2(PanelWidth - 32f, RowHeight));
			row.root.pivot = new Vector2(0f, 0.5f);
			row.root.anchoredPosition = new Vector2(16f, -HeaderHeight - i * RowHeight - RowHeight / 2f);

			row.box = PixelUI.Frame(row.root, "Box", PixelUI.Edge, PixelUI.Border);
			row.box.raycastTarget = false;
			PixelUI.Place(row.box.rectTransform, new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(32f, 32f));
			row.box.rectTransform.pivot = new Vector2(0f, 0.5f);

			row.tick = PixelUI.NewRect(row.box.rectTransform, "Tick").gameObject.AddComponent<Image>();
			row.tick.sprite = TickSprite();
			row.tick.raycastTarget = false;
			PixelUI.Stretch(row.tick.rectTransform, 5f);

			(string en, string vi) text = StepText[i];
			row.label = PixelUI.Label(row.root, Loc.Pick(text.en, text.vi), 26f, PixelUI.Muted, TextAlignmentOptions.Left);
			PixelUI.Place(row.label.rectTransform, new Vector2(0f, 0.5f), new Vector2(50f, 0f), new Vector2(PanelWidth - 90f, RowHeight - 6f));
			row.label.rectTransform.pivot = new Vector2(0f, 0.5f);
			rows[i] = row;
		}

		// The finale: a big line in the middle of the screen with fireworks around it.
		banner = PixelUI.NewRect(screen, "FlightSchoolDone");
		PixelUI.Stretch(banner);
		banner.gameObject.AddComponent<UiFireworks>();
		Image headline = PixelUI.PixelText(banner, "FLIGHT SCHOOL COMPLETE!", 9f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.SetPixelTextFit(headline, "FLIGHT SCHOOL COMPLETE!", 9f, 1500f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(headline.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 160f), headline.rectTransform.sizeDelta);
		TextMeshProUGUI sub = PixelUI.Label(banner, Loc.Pick("You can fly. Now go win.", "Bạn đã biết bay. Giờ thì giành chiến thắng nào!"), 34f,
			PixelUI.Text, TextAlignmentOptions.Center);
		PixelUI.Place(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 80f), new Vector2(1200f, 50f));
		banner.gameObject.SetActive(false);
	}

	// ---- Pixel sprites --------------------------------------------------------------------------------------

	private static Sprite tickSprite;
	private static Sprite arrowSprite;

	private static Sprite TickSprite() {
		if (tickSprite == null) {
			tickSprite = Pixels(new[] {
				".........",
				".......WW",
				"......WW.",
				".....WW..",
				"WW..WW...",
				".WWWW....",
				"..WW.....",
				".........",
				".........",
			}, 100f);
		}
		return tickSprite;
	}

	private static Sprite ArrowSprite() {
		if (arrowSprite == null) {
			arrowSprite = Pixels(new[] {
				"DD.......",
				"DWDD.....",
				"DWWWDD...",
				"DWWWWWDD.",
				"DWWWWWWWD",
				"DWWWWWDD.",
				"DWWWDD...",
				"DWDD.....",
				"DD.......",
			}, 9f / 0.7f); // about 0.7 world units across
		}
		return arrowSprite;
	}

	private static Sprite Pixels(string[] rows, float pixelsPerUnit) {
		int size = rows.Length;
		Color32[] pixels = new Color32[size * size];
		for (int row = 0; row < size; row++) {
			for (int x = 0; x < size; x++) {
				char c = x < rows[row].Length ? rows[row][x] : '.';
				pixels[(size - 1 - row) * size + x] = c == 'D' ? (Color32)PixelUI.Edge
					: c == 'W' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);
	}
}
