using UnityEngine;

// What a black hole looks like and how it pulls, on every machine. Ships move by local physics here (only the
// rotation is network-synced), so each screen applies the same pull to the ships it simulates; the host also
// re-syncs the ships it pulls now and then (ItemSystem), which keeps everyone in the same place.
public class BlackHoleView : MonoBehaviour {
	private const float RingInterval = 0.18f;
	private static readonly Color RingColor = new Color(0.62f, 0.4f, 1f, 0.85f);

	public ulong ownerId;

	private Transform swirl;
	private float nextRingAt;

	private static Sprite coreSprite;
	private static Sprite swirlSprite;

	public static BlackHoleView Create(Vector2 position, ulong ownerId) {
		GameObject go = new GameObject("BlackHole");
		go.transform.position = position;
		BlackHoleView view = go.AddComponent<BlackHoleView>();
		view.ownerId = ownerId;

		SpriteRenderer core = go.AddComponent<SpriteRenderer>();
		core.sprite = CoreSprite();
		core.sortingOrder = -35;
		go.transform.localScale = Vector3.one * ItemSystem.BlackHoleCoreRadius * 2.4f;

		GameObject swirlGo = new GameObject("Swirl");
		swirlGo.transform.SetParent(go.transform, false);
		SpriteRenderer swirlRenderer = swirlGo.AddComponent<SpriteRenderer>();
		swirlRenderer.sprite = SwirlSprite();
		swirlRenderer.sortingOrder = -34;
		swirlGo.transform.localScale = Vector3.one * 1.8f;
		view.swirl = swirlGo.transform;

		GameEffects.Ring(position, RingColor, 0.5f, ItemSystem.BlackHolePullRadius * 2f, 0.35f);
		return view;
	}

	private void Update() {
		if (swirl != null) swirl.Rotate(0f, 0f, 240f * Time.deltaTime);

		// Rings closing in from the edge of the pull, so the reach reads at a glance.
		if (Time.time >= nextRingAt) {
			nextRingAt = Time.time + RingInterval;
			GameEffects.Ring(transform.position, RingColor, ItemSystem.BlackHolePullRadius * 2f, 0.6f, 0.55f);
		}
	}

	private void FixedUpdate() {
		Vector2 centre = transform.position;
		foreach (ShipNetwork ship in ShipNetwork.All) {
			if (ship == null || !ship.IsSpawned || ship.PlayerId == ownerId) continue;
			Rigidbody2D body = ship.GetComponent<Rigidbody2D>();
			if (body == null) continue;

			Vector2 toCentre = centre - body.position;
			float distance = toCentre.magnitude;
			if (distance > ItemSystem.BlackHolePullRadius || distance < 0.05f) continue;

			// Stronger closer in, so a ship near the edge can still fight its way out.
			float strength = ItemSystem.BlackHolePull * (1f - distance / ItemSystem.BlackHolePullRadius * 0.6f);
			body.linearVelocity += toCentre / distance * strength * Time.fixedDeltaTime;
		}
	}

	// A dark disc with a purple rim.
	private static Sprite CoreSprite() {
		if (coreSprite != null) return coreSprite;
		const int size = 24;
		Color32[] pixels = new Color32[size * size];
		float centre = (size - 1) / 2f;
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float d = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
				pixels[y * size + x] = d > centre ? new Color32(0, 0, 0, 0)
					: d > centre - 2f ? new Color32(0x9b, 0x6b, 0xff, 255)
					: d > centre - 4f ? new Color32(0x3a, 0x1d, 0x6e, 255)
					: new Color32(0x04, 0x02, 0x0a, 255);
			}
		}
		coreSprite = MakeSprite(pixels, size);
		return coreSprite;
	}

	// Two curved arms that spin around the core.
	private static Sprite SwirlSprite() {
		if (swirlSprite != null) return swirlSprite;
		const int size = 32;
		Color32[] pixels = new Color32[size * size];
		float centre = (size - 1) / 2f;
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Vector2 offset = new Vector2(x - centre, y - centre);
				float d = offset.magnitude;
				float angle = Mathf.Atan2(offset.y, offset.x) + d * 0.35f; // arms bend as they go out
				float arm = Mathf.Abs(Mathf.Sin(angle));
				bool on = d > 5f && d < centre && arm > 0.92f;
				pixels[y * size + x] = on ? new Color32(0xc8, 0xa8, 0xff, (byte)(255 * (1f - d / centre * 0.6f))) : new Color32(0, 0, 0, 0);
			}
		}
		swirlSprite = MakeSprite(pixels, size);
		return swirlSprite;
	}

	private static Sprite MakeSprite(Color32[] pixels, int size) {
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
	}
}
