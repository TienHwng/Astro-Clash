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

		PowerUpType held = ItemSystem.GetLocalHeld();
		bool shot = ItemSystem.IsAimed(held) && MobileControls.TryGetPowerAim(out _);
		shotLine.gameObject.SetActive(shot);
		foreach (SpriteRenderer dot in dots) dot.gameObject.SetActive(!shot);
		if (shot) {
			DrawShotLine(origin + dir * ShotStart, dir, held == PowerUpType.Lazer ? ItemSystem.LaserRange : ItemSystem.MissileSearchRange);
			return;
		}

		Color color = ship.input.AimTarget != null ? PixelUI.Red : PixelUI.Cyan;

		for (int i = 0; i < DotCount; i++) {
			dots[i].transform.position = origin + dir * (FirstDot + i * DotSpacing);
			color.a = Mathf.Lerp(0.85f, 0.15f, i / (DotCount - 1f));
			dots[i].color = color;
		}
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
	}
}
