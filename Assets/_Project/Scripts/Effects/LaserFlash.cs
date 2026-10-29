using UnityEngine;

// The laser itself is instant and the host only keeps the beam for a fifth of a second, which was easy to miss.
// Every screen adds this flash when a new beam appears: a wide glow and a bright core that flicker and fade
// over ShowSeconds, plus sparks where the beam stopped. Purely visual, nothing goes over the network.
public class LaserFlash : MonoBehaviour {
	private const float ShowSeconds = 0.7f;
	private const float CoreWidth = 0.22f;
	private const float GlowWidth = 0.7f;

	private SpriteRenderer core;
	private SpriteRenderer glow;
	private float startedAt;

	public static void Play(Vector2 start, Vector2 end) {
		Vector2 delta = end - start;
		if (delta.sqrMagnitude < 0.0001f) return;

		GameObject go = new GameObject("LaserFlash");
		go.transform.position = (start + end) / 2f;
		go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
		LaserFlash flash = go.AddComponent<LaserFlash>();
		flash.glow = flash.Strip("Glow", delta.magnitude, GlowWidth, 4);
		flash.core = flash.Strip("Core", delta.magnitude, CoreWidth, 5);
		flash.startedAt = Time.time;
		GameEffects.HitSparks(end);
	}

	private SpriteRenderer Strip(string name, float length, float width, int order) {
		GameObject strip = new GameObject(name);
		strip.transform.SetParent(transform, false);
		strip.transform.localScale = new Vector3(length, width, 1f);
		SpriteRenderer renderer = strip.AddComponent<SpriteRenderer>();
		renderer.sprite = GameEffects.PixelSprite();
		renderer.sortingOrder = order;
		return renderer;
	}

	private void Update() {
		float t = (Time.time - startedAt) / ShowSeconds;
		if (t >= 1f) {
			Destroy(gameObject);
			return;
		}

		// Bright for a moment, then a fast flicker while it fades and thins out.
		float fade = t < 0.15f ? 1f : 1f - (t - 0.15f) / 0.85f;
		bool flickerOn = t < 0.15f || Mathf.Repeat(Time.time * 18f, 1f) < 0.6f;
		float alpha = fade * (flickerOn ? 1f : 0.45f);
		core.color = new Color(0.85f, 1f, 1f, alpha);
		glow.color = new Color(0.3f, 0.85f, 1f, alpha * 0.35f);
		core.transform.localScale = new Vector3(core.transform.localScale.x, CoreWidth * Mathf.Lerp(1f, 0.4f, t), 1f);
	}
}
