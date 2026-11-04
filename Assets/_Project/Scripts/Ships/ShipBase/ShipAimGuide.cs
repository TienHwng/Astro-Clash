using UnityEngine;

// A short dotted line in front of your own ship showing where the next shot goes while aiming with the
// on-screen joystick. It turns red while aim assist is locked onto a ship. While a laser or missile is aimed
// with POWER, a straight line shows its path instead (stopping at walls), red when it would hit a ship.
// Only drawn on the owner's machine.
public class ShipAimGuide : MonoBehaviour {
	private const int DotCount = 7;
	private const float FirstDot = 0.9f;
	private const float DotSpacing = 0.42f;
	private const float DotSize = 0.09f;

	private ShipNetwork network;
	private ShipController ship;
	private Transform root;
	private SpriteRenderer[] dots;
	private SpriteRenderer shotLine;
	private SpriteRenderer[] dashChevrons;
	private SpriteRenderer dashHead;

	// The dash arrow: pixel chevrons every ChevronSpacing along the path, and a solid pixel head at the end.
	private const int MaxChevrons = 10;
	private const float ChevronSpacing = 0.6f;
	private const float ChevronSize = 0.45f;
	private const float HeadSize = 0.85f;
	private static Sprite chevronSprite;
	private static Sprite headSprite;

	private const float ShotLineWidth = 0.1f;

	// The laser / missile line while it is shown, for the mini map.
	public static bool ShotShown { get; private set; }
	public static Vector2 ShotFrom { get; private set; }
	public static Vector2 ShotTo { get; private set; }
	public static bool ShotOnTarget { get; private set; }

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		ShotShown = false;
	}
	private const float ShotStart = 0.8f; // where items leave the ship (ItemSystem fires from 0.8 ahead)

	private void Awake() {
		network = GetComponent<ShipNetwork>();
		ship = GetComponent<ShipController>();
	}

	private void OnDisable() {
		if (root != null) root.gameObject.SetActive(false);
		ShotShown = false;
	}

	private void OnDestroy() {
		if (root != null) Destroy(root.gameObject);
	}

	private void LateUpdate() {
		bool show = network != null && network.IsSpawned && network.IsOwner && !network.IsBot
			&& MobileControls.IsActive && Time.timeScale > 0f
			&& ship != null && ship.input != null && ship.health != null && !ship.health.IsDead;
		ShotShown = false;
		if (!show) {
			if (root != null) root.gameObject.SetActive(false);
			return;
		}
		if (root == null) Build();
		root.gameObject.SetActive(true);

		Vector2 origin = transform.position;
		Vector2 dir = ship.input.MouseWorldPos - origin;
		dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : (Vector2)transform.up;

		DrawDashArrow();

		PowerUpType held = ItemSystem.GetLocalHeld();
		bool shot = ItemSystem.IsAimed(held) && MobileControls.TryGetPowerAim(out _);
		shotLine.gameObject.SetActive(shot);
		foreach (SpriteRenderer dot in dots) dot.gameObject.SetActive(!shot);
		if (shot) {
			DrawShotLine(origin + dir * ShotStart, dir, ItemSystem.AimRange(held));
			return;
		}

		Color color = ship.input.AimTarget != null ? PixelUI.Red : PixelUI.Cyan;

		for (int i = 0; i < DotCount; i++) {
			dots[i].transform.position = origin + dir * (FirstDot + i * DotSpacing);
			color.a = Mathf.Lerp(0.85f, 0.15f, i / (DotCount - 1f));
			dots[i].color = color;
		}
	}

	// While DASH is held: an arrow from the ship as long as the dash (shorter if a wall is in the way), pointing
	// where the ship will go. Red when the dash would ram an enemy, grey when there is not enough stamina.
	private void DrawDashArrow() {
		bool shown = MobileControls.TryGetDashPreview(out Vector2 aim);
		dashHead.gameObject.SetActive(shown);
		if (!shown) {
			foreach (SpriteRenderer chevron in dashChevrons) chevron.gameObject.SetActive(false);
			return;
		}

		Vector2 dir = aim != Vector2.zero ? aim : (Vector2)transform.up;
		Vector2 start = transform.position;
		float length = ShipArcDash.DashDistance;
		foreach (RaycastHit2D hit in Physics2D.CircleCastAll(start, 0.35f, dir, length)) {
			Collider2D other = hit.collider;
			if (other == null || other.isTrigger) continue;
			Rigidbody2D body = other.attachedRigidbody;
			if (body != null && body.bodyType != RigidbodyType2D.Static) continue;
			length = Mathf.Min(length, hit.distance);
		}

		bool rams = false;
		foreach (ShipNetwork other in ShipNetwork.All) {
			if (other == null || other == network || !other.IsSpawned) continue;
			Vector2 offset = (Vector2)other.transform.position - start;
			float along = Vector2.Dot(offset, dir);
			float sideways = Mathf.Abs(offset.x * dir.y - offset.y * dir.x);
			if (along > 0f && along <= length + 0.6f && sideways <= 0.9f) rams = true;
		}

		ShipArcDash dash = ship.abilities != null ? ship.abilities.arcDash : null;
		bool ready = dash == null || dash.CanStart;
		Color color = !ready ? new Color(0.6f, 0.65f, 0.75f, 0.55f) : rams ? PixelUI.Red : PixelUI.Cyan;
		if (ready) color.a = 0.9f;

		Quaternion rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
		float headAt = Mathf.Max(0.9f, length - HeadSize * 0.5f);
		dashHead.transform.SetPositionAndRotation(start + dir * headAt, rotation);
		dashHead.color = color;

		// Chevrons from just past the ship up to the head; they drift forward a little so the path reads as motion.
		float drift = Mathf.Repeat(Time.time * 1.5f, 1f) * ChevronSpacing;
		for (int i = 0; i < dashChevrons.Length; i++) {
			float at = 0.9f + drift + i * ChevronSpacing;
			bool visible = at < headAt - HeadSize * 0.6f;
			dashChevrons[i].gameObject.SetActive(visible);
			if (!visible) continue;
			dashChevrons[i].transform.SetPositionAndRotation(start + dir * at, rotation);
			Color faded = color;
			faded.a *= Mathf.Lerp(0.45f, 1f, at / Mathf.Max(0.01f, headAt));
			dashChevrons[i].color = faded;
		}
	}

	// Pixel sprites pointing right (+x), white with a dark outline so the colour comes from the tint.
	private static Sprite ChevronSprite() {
		if (chevronSprite == null) {
			chevronSprite = PixelSprite(new[] {
				"DDD....",
				"DWWD...",
				".DWWD..",
				"..DWWD.",
				".DWWD..",
				"DWWD...",
				"DDD....",
			}, ChevronSize);
		}
		return chevronSprite;
	}

	private static Sprite HeadSprite() {
		if (headSprite == null) {
			headSprite = PixelSprite(new[] {
				"DD.......",
				"DWDD.....",
				"DWWWDD...",
				"DWWWWWDD.",
				"DWWWWWWWD",
				"DWWWWWDD.",
				"DWWWDD...",
				"DWDD.....",
				"DD.......",
			}, HeadSize);
		}
		return headSprite;
	}

	private static Sprite PixelSprite(string[] rows, float worldSize) {
		int size = rows.Length;
		Color32[] pixels = new Color32[size * size];
		for (int row = 0; row < size; row++) {
			for (int x = 0; x < size; x++) {
				char c = x < rows[row].Length ? rows[row][x] : '.';
				pixels[(size - 1 - row) * size + x] = c == 'D' ? new Color32(0x0a, 0x0d, 0x17, 255)
					: c == 'W' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size / worldSize);
	}

	// Up to the first wall; red when an enemy ship sits on the line before it (as the laser decides hits).
	private void DrawShotLine(Vector2 start, Vector2 dir, float range) {
		float length = range;
		foreach (RaycastHit2D hit in Physics2D.RaycastAll(start, dir, range)) {
			Collider2D other = hit.collider;
			if (other == null || other.isTrigger) continue;
			if (other.GetComponentInParent<ShipNetwork>() != null || other.GetComponentInParent<ProjectileBase>() != null) continue;
			length = Mathf.Min(length, hit.distance);
		}

		bool onTarget = false;
		foreach (ShipNetwork other in ShipNetwork.All) {
			if (other == null || other == network || !other.IsSpawned) continue;
			Vector2 offset = (Vector2)other.transform.position - start;
			float along = Vector2.Dot(offset, dir);
			float sideways = Mathf.Abs(offset.x * dir.y - offset.y * dir.x);
			if (along >= 0f && along <= length && sideways <= ItemSystem.LaserHitRadius) onTarget = true;
		}

		Color color = onTarget ? PixelUI.Red : PixelUI.Yellow;
		color.a = onTarget ? 0.95f : 0.7f;
		shotLine.color = color;
		shotLine.transform.position = start + dir * (length / 2f);
		shotLine.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
		shotLine.transform.localScale = new Vector3(length, ShotLineWidth, 1f);

		ShotShown = true;
		ShotFrom = start;
		ShotTo = start + dir * length;
		ShotOnTarget = onTarget;
	}

	// The dots live outside the ship so they keep their size and are not rotated with it.
	private void Build() {
		root = new GameObject("AimGuide").transform;
		dots = new SpriteRenderer[DotCount];
		for (int i = 0; i < DotCount; i++) {
			GameObject dot = new GameObject("Dot");
			dot.transform.SetParent(root, false);
			dot.transform.localScale = Vector3.one * DotSize;
			dots[i] = dot.AddComponent<SpriteRenderer>();
			dots[i].sprite = GameEffects.PixelSprite();
			dots[i].sortingOrder = 5;
		}

		GameObject line = new GameObject("ShotLine");
		line.transform.SetParent(root, false);
		shotLine = line.AddComponent<SpriteRenderer>();
		shotLine.sprite = GameEffects.PixelSprite();
		shotLine.sortingOrder = 5;
		line.SetActive(false);

		dashChevrons = new SpriteRenderer[MaxChevrons];
		for (int i = 0; i < MaxChevrons; i++) dashChevrons[i] = ArrowPart("DashChevron", ChevronSprite());
		dashHead = ArrowPart("DashArrowHead", HeadSprite());
	}

	private SpriteRenderer ArrowPart(string name, Sprite sprite) {
		GameObject part = new GameObject(name);
		part.transform.SetParent(root, false);
		SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
		renderer.sprite = sprite;
		renderer.sortingOrder = 6;
		part.SetActive(false);
		return renderer;
	}
}
