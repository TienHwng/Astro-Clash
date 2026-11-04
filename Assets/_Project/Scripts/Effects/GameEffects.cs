using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

// Small pixel-art effects that make hits and shots feel punchy: muzzle flashes, hit sparks, ship explosions,
// a white flash on the ship that was hit, and a camera shake for the local player. Everything is local
// (each machine plays the effect when it sees the event), so nothing extra goes over the network.
public static class GameEffects {
	private static Sprite square;
	private static Sprite flash;
	private static Sprite cross;
	private static Sprite ring;

	// ---- Public effects ---------------------------------------------------------------------------------------

	public static void MuzzleFlash(Vector2 position, Vector2 direction) {
		SpawnFlash(position + direction * 0.15f, 0.55f, new Color(1f, 0.95f, 0.6f, 1f), 0.07f);
		SpawnSparks(position, direction, 4, 25f, 3f, 6f, new Color(1f, 0.85f, 0.4f, 1f), 0.12f, 0.06f);
	}

	public static void HitSparks(Vector2 position) {
		SpawnFlash(position, 0.7f, Color.white, 0.08f);
		SpawnSparks(position, Vector2.up, 8, 180f, 3f, 7f, new Color(1f, 0.6f, 0.3f, 1f), 0.25f, 0.08f);
	}

	public static void ShipExplosion(Vector2 position) {
		SpawnFlash(position, 2.2f, new Color(1f, 0.9f, 0.55f, 1f), 0.18f);
		SpawnSparks(position, Vector2.up, 18, 180f, 4f, 11f, new Color(1f, 0.55f, 0.2f, 1f), 0.6f, 0.12f);
		SpawnSparks(position, Vector2.up, 10, 180f, 2f, 6f, new Color(0.85f, 0.85f, 0.9f, 1f), 0.9f, 0.1f); // debris
		Ring(position, new Color(1f, 0.7f, 0.35f, 0.9f), 0.6f, 4.5f, 0.35f); // shockwave
	}

	// A ship arriving: a ring in its colour closes in, then a small flash where it lands.
	public static void WarpIn(Vector2 position, Color tint) {
		tint.a = 0.9f;
		Ring(position, tint, 3.2f, 0.6f, 0.3f);
		SpawnFlash(position, 1.2f, Color.Lerp(tint, Color.white, 0.6f), 0.12f);
		SpawnSparks(position, Vector2.up, 8, 180f, 2f, 4f, Color.Lerp(tint, Color.white, 0.3f), 0.3f, 0.07f);
	}

	// A pixel ring that grows (or shrinks) from one size to another while it fades.
	public static void Ring(Vector2 position, Color color, float fromSize, float toSize, float life) {
		Spawn(position, RingSprite(), color, 5).Begin(Vector2.zero, life, fromSize, toSize);
	}

	// A fading copy of a ship sprite, left behind while it dashes.
	public static void Afterimage(SpriteRenderer source, Color tint) {
		if (source == null || source.sprite == null) return;
		EffectParticle ghost = Spawn(source.transform.position, source.sprite, tint, source.sortingOrder - 1);
		ghost.Renderer.sortingLayerID = source.sortingLayerID;
		ghost.transform.rotation = source.transform.rotation;
		float size = source.transform.lossyScale.x;
		ghost.Begin(Vector2.zero, 0.22f, size, size * 0.9f);
	}

	// Pixel text that drifts up and fades, e.g. "+1" over a ship you destroyed.
	public static void FloatingText(Vector2 position, string text, Color color) {
		Spawn(position, PixelFont.Render(text, color), Color.white, 9).Begin(new Vector2(0f, 2.2f), 0.9f, 7f, 6f);
	}

	// One fading pixel, used for trails and smoke.
	public static void Pixel(Vector2 position, Vector2 velocity, Color color, float life, float size) {
		Spawn(position, SquareSprite(), color, -2).Begin(velocity, life, size, size * 0.3f);
	}

	// An X where your own bullet hit a ship, so a hit reads differently from a near miss.
	public static void HitMarker(Vector2 position) {
		Spawn(position, CrossSprite(), Color.white, 8).Begin(Vector2.zero, 0.22f, 1.1f, 0.7f);
	}

	// The shared single-pixel sprite, for other scripts that draw with pixels.
	public static Sprite PixelSprite() => SquareSprite();

	// Briefly turns a ship white so the hit reads clearly.
	public static void FlashSprite(SpriteRenderer renderer) {
		if (renderer == null) return;
		HitFlash existing = renderer.GetComponent<HitFlash>();
		if (existing == null) existing = renderer.gameObject.AddComponent<HitFlash>();
		existing.Play();
	}

	public static void ShakeCamera(float strength, float duration) {
		CameraShake.Play(strength, duration);
	}

	// ---- Building blocks --------------------------------------------------------------------------------------

	// Effect sprites are reused instead of created and destroyed: a busy fight makes hundreds every second,
	// and the garbage from that causes stutters on phones. A scene change destroys the pooled ones, which
	// are then simply skipped.
	private const int MaxPooled = 400;
	private static readonly Stack<EffectParticle> pool = new Stack<EffectParticle>();

	private static EffectParticle Spawn(Vector2 position, Sprite sprite, Color color, int sortingOrder) {
		EffectParticle particle = null;
		while (pool.Count > 0 && particle == null) particle = pool.Pop();
		if (particle == null) {
			GameObject go = new GameObject("Effect");
			go.AddComponent<SpriteRenderer>();
			particle = go.AddComponent<EffectParticle>();
		}

		particle.transform.position = new Vector3(position.x, position.y, 0f);
		particle.transform.rotation = Quaternion.identity; // pooled afterimages may have been rotated
		SpriteRenderer renderer = particle.Renderer;
		renderer.sprite = sprite;
		renderer.color = color;
		renderer.sortingLayerID = 0; // the Default layer
		renderer.sortingOrder = sortingOrder;
		particle.gameObject.SetActive(true);
		return particle;
	}

	internal static void Release(EffectParticle particle) {
		if (pool.Count >= MaxPooled) {
			Object.Destroy(particle.gameObject);
			return;
		}
		particle.gameObject.SetActive(false);
		pool.Push(particle);
	}

	private static void SpawnFlash(Vector2 position, float size, Color color, float life) {
		Spawn(position, FlashSprite(), color, 7).Begin(Vector2.zero, life, size, size * 1.3f);
	}

	private static void SpawnSparks(Vector2 position, Vector2 direction, int count, float spreadDegrees, float minSpeed, float maxSpeed,
		Color color, float life, float size) {
		float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
		for (int i = 0; i < count; i++) {
			float angle = (baseAngle + Random.Range(-spreadDegrees, spreadDegrees)) * Mathf.Deg2Rad;
			Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(minSpeed, maxSpeed);

			Color tint = Color.Lerp(color, Color.white, Random.value * 0.4f);
			Spawn(position, SquareSprite(), tint, 6).Begin(velocity, life * Random.Range(0.7f, 1.2f), size, size * 0.4f);
		}
	}

	// A single white pixel, scaled to the particle size.
	private static Sprite SquareSprite() {
		if (square != null) return square;
		Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
		texture.SetPixel(0, 0, Color.white);
		texture.Apply();
		square = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
		return square;
	}

	// A chunky pixel star used for flashes.
	private static Sprite FlashSprite() {
		if (flash != null) return flash;
		flash = SpriteFromRows(new[] {
			"....#....",
			"....#....",
			"...###...",
			"..#####..",
			"#########",
			"..#####..",
			"...###...",
			"....#....",
			"....#....",
		});
		return flash;
	}

	// A hollow-centred pixel X used for hit markers.
	private static Sprite CrossSprite() {
		if (cross != null) return cross;
		cross = SpriteFromRows(new[] {
			"##.....##",
			"###...###",
			".##...##.",
			".........",
			".........",
			".........",
			".##...##.",
			"###...###",
			"##.....##",
		});
		return cross;
	}

	// A thin pixel circle, one world unit across at scale 1.
	private static Sprite RingSprite() {
		if (ring != null) return ring;

		const int size = 24;
		Color32[] pixels = new Color32[size * size];
		float centre = (size - 1) / 2f;
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
				bool onRing = distance >= centre - 1.6f && distance <= centre;
				pixels[y * size + x] = onRing ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		ring = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
		return ring;
	}

	// Builds a square sprite from rows of '#' (white) and '.' (clear), top row first.
	private static Sprite SpriteFromRows(string[] rows) {
		int size = rows.Length;
		Color32[] pixels = new Color32[size * size];
		for (int row = 0; row < size; row++) {
			for (int x = 0; x < size; x++) {
				pixels[(size - 1 - row) * size + x] = rows[row][x] == '#' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
	}
}

// Moves, shrinks and fades one effect sprite, then hands it back to the pool.
public class EffectParticle : MonoBehaviour {
	private Vector2 velocity;
	private float life;
	private float age;
	private float startSize;
	private float endSize;
	private SpriteRenderer spriteRenderer;
	private Color startColor;

	public SpriteRenderer Renderer => spriteRenderer != null ? spriteRenderer : spriteRenderer = GetComponent<SpriteRenderer>();

	public void Begin(Vector2 initialVelocity, float lifetime, float fromSize, float toSize) {
		velocity = initialVelocity;
		life = Mathf.Max(0.01f, lifetime);
		startSize = fromSize;
		endSize = toSize;
		age = 0f;
		startColor = Renderer.color;
		transform.localScale = Vector3.one * startSize;
	}

	private void Update() {
		age += Time.deltaTime;
		float t = age / life;
		if (t >= 1f) {
			GameEffects.Release(this);
			return;
		}

		transform.position += (Vector3)(velocity * Time.deltaTime);
		velocity *= 1f - Mathf.Clamp01(4f * Time.deltaTime); // drag
		transform.localScale = Vector3.one * Mathf.Lerp(startSize, endSize, t);
		Color color = startColor;
		color.a = startColor.a * (1f - t);
		Renderer.color = color;
	}
}

// A two-frame white flash on a ship sprite.
public class HitFlash : MonoBehaviour {
	private const float Duration = 0.12f;

	private SpriteRenderer spriteRenderer;
	private float endsAt;
	private bool playing;

	public void Play() {
		if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
		endsAt = Time.time + Duration;
		playing = true;
	}

	private void LateUpdate() {
		if (!playing || spriteRenderer == null) return;

		if (Time.time >= endsAt) {
			spriteRenderer.color = Color.white;
			playing = false;
			return;
		}
		// Sprites are tinted by multiplying, so alternate a bright tint with a red one to read as a flash.
		bool bright = Mathf.Repeat(Time.time * 30f, 1f) < 0.5f;
		spriteRenderer.color = bright ? new Color(1f, 1f, 1f, 0.35f) : new Color(1f, 0.35f, 0.35f, 1f);
	}
}

// Offsets the camera after Cinemachine has placed it, so the shake works with any virtual camera setup.
public static class CameraShake {
	private static float strength;
	private static float endsAt;
	private static float duration;
	private static bool hooked;

	public static void Play(float newStrength, float newDuration) {
		if (!hooked) {
			CinemachineCore.CameraUpdatedEvent.AddListener(ApplyShake);
			hooked = true;
		}

		// A stronger shake replaces a weaker one; otherwise extend the current one.
		if (Time.time >= endsAt || newStrength >= strength) {
			strength = newStrength;
			duration = newDuration;
			endsAt = Time.time + newDuration;
		}
	}

	private static void ApplyShake(CinemachineBrain brain) {
		if (brain == null || Time.time >= endsAt) return;
		Camera camera = brain.OutputCamera;
		if (camera == null) return;

		float fade = (endsAt - Time.time) / Mathf.Max(0.01f, duration);
		Vector2 offset = Random.insideUnitCircle * strength * fade;
		camera.transform.position += new Vector3(offset.x, offset.y, 0f);
	}
}
