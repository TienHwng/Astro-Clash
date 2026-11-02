using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody2D))]
public class BulletNetwork : ProjectileBase {
	// Bullets are drawn bigger (with a soft halo in the shooter's colour) so they are easier to see and dodge.
	// The collider is shrunk by the same amount, so the hitbox stays exactly as before.
	private const float VisualScale = 1.7f;
	private const float HaloScale = 2.6f;   // relative to the bullet sprite
	private const float HaloAlpha = 0.35f;
	private const float TrailInterval = 0.02f; // a short trail of fading pixels shows which way a bullet flies

	private static Sprite haloSprite;

	private SpriteRenderer body;
	private SpriteRenderer halo;
	private float nextTrailAt;

	protected override void Awake() {
		base.Awake();

		transform.localScale *= VisualScale;
		foreach (CircleCollider2D circle in GetComponents<CircleCollider2D>()) circle.radius /= VisualScale;
		foreach (BoxCollider2D box in GetComponents<BoxCollider2D>()) box.size /= VisualScale;

		body = GetComponent<SpriteRenderer>();
		if (body == null) return;

		GameObject go = new GameObject("Halo");
		go.transform.SetParent(transform, false);
		go.transform.localScale = Vector3.one * HaloScale;
		halo = go.AddComponent<SpriteRenderer>();
		halo.sprite = HaloSprite();
		halo.sortingLayerID = body.sortingLayerID;
		halo.sortingOrder = body.sortingOrder - 1;
	}

	// The bullet takes its shooter's colour after spawning; the halo follows it.
	private void LateUpdate() {
		if (halo == null) return;
		Color color = body.color;
		color.a *= HaloAlpha;
		halo.color = color;

		if (!IsSpawned || Time.time < nextTrailAt || rb == null || rb.linearVelocity.sqrMagnitude < 1f) return;
		nextTrailAt = Time.time + TrailInterval;
		Color trail = Color.Lerp(body.color, Color.white, 0.25f);
		trail.a = 0.7f;
		GameEffects.Pixel(rb.position, Vector2.zero, trail, 0.16f, 0.14f);
	}

	// A soft round glow, one world unit across at scale 1 (matching a 1-unit bullet sprite).
	private static Sprite HaloSprite() {
		if (haloSprite != null) return haloSprite;

		const int size = 16;
		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float dx = (x + 0.5f) / size * 2f - 1f;
				float dy = (y + 0.5f) / size * 2f - 1f;
				float fade = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
				pixels[y * size + x] = new Color32(255, 255, 255, (byte)(fade * fade * 255f));
			}
		}
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		haloSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
		return haloSprite;
	}
}
