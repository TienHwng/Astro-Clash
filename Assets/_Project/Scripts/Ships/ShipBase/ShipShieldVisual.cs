using UnityEngine;

// A pixel-art ring around the ship while its shield is up. Added to the ship by ShipNetwork.
public class ShipShieldVisual : MonoBehaviour {
	private const int Size = 64;
	private const float PixelsPerUnit = 32f;

	private Health health;
	private SpriteRenderer ring;

	private void Awake() {
		ShipController controller = GetComponent<ShipController>();
		health = controller != null ? controller.health : null;

		GameObject go = new GameObject("ShieldRing");
		go.transform.SetParent(transform, false);
		ring = go.AddComponent<SpriteRenderer>();
		ring.sprite = CreateRingSprite();
		ring.sortingOrder = 5;
		ring.enabled = false;
	}

	private void Update() {
		bool shielded = health != null && health.HasShield.Value && !health.IsDead;
		ring.enabled = shielded;
		if (!shielded) return;

		// Keep the ring upright and give it a gentle pulse.
		ring.transform.rotation = Quaternion.identity;
		float pulse = 1f + Mathf.Sin(Time.time * 6f) * 0.04f;
		ring.transform.localScale = new Vector3(pulse, pulse, 1f);
	}

	private static Sprite CreateRingSprite() {
		Color32 edge = new Color32(0x4f, 0xc3, 0xe6, 255);
		Color32 glow = new Color32(0x4f, 0xc3, 0xe6, 40);
		Color32 clear = new Color32(0, 0, 0, 0);

		Color32[] pixels = new Color32[Size * Size];
		float centre = (Size - 1) / 2f;
		for (int y = 0; y < Size; y++) {
			for (int x = 0; x < Size; x++) {
				float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
				Color32 color = clear;
				if (distance >= 29f && distance < 31f) color = ((x + y) / 3) % 4 == 0 ? clear : edge;
				else if (distance < 29f) color = glow;
				pixels[y * Size + x] = color;
			}
		}

		Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
	}
}
