using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// A red glow on the screen edge on the side a hit came from, so on a small phone screen you can tell who is
// shooting you. Clients are not told who dealt the damage, so the side is worked out locally: an enemy bullet
// that just vanished next to your ship (pointing at the ship that fired it), else an enemy bullet still beside
// you, else an enemy ship close enough to have rammed you. The health drop and the bullet's despawn can arrive
// in either order, so a hit with no explanation yet waits a moment for the bullet. MatchManager adds this.
public class HitDirectionIndicator : MonoBehaviour {
	private const int SortingOrder = 91;        // with the edge arrows: above the on-screen controls, under the menu
	private const float EdgeInset = 34f;        // UI units between the glow and the screen edge
	private const float ShowSeconds = 1.1f;
	private const float MatchWindow = 0.3f;     // a hit and a vanished bullet this close in time belong together
	private const float BulletRange = 2.5f;     // a bullet this close to the ship when it hit you
	private const float RamRange = 4f;
	private const int MaxShown = 3;

	private static HitDirectionIndicator instance;

	// The last enemy projectile that vanished near the local ship, and an unexplained hit waiting for one.
	private static float projectileGoneAt = -10f;
	private static ulong projectileOwner;
	private static Vector2 projectilePosition;
	private static Vector2 projectileVelocity;
	private static float pendingHitAt = -10f;

	private RectTransform root;
	private Sprite glowSprite;
	private readonly List<Image> glows = new List<Image>();
	private readonly List<float> shownAt = new List<float>();

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		instance = null;
		projectileGoneAt = pendingHitAt = -10f;
	}

	private void Awake() {
		instance = this;
		RectTransform screen = PixelUI.CreateScreen(transform, "HitDirectionCanvas", SortingOrder);
		root = (RectTransform)screen.parent; // the whole screen, not just the safe area
		glowSprite = CreateGlowSprite();
	}

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	// ---- Events --------------------------------------------------------------------------------------------

	// Health calls this on the owner's machine when the local ship loses health.
	public static void LocalShipHit(Vector2 shipPosition) {
		if (instance == null) return;
		if (FindSource(shipPosition, out Vector2 source)) instance.Show(source - shipPosition);
		else pendingHitAt = Time.time;
	}

	// ProjectileBase calls this on every machine when a projectile goes away.
	public static void ProjectileGone(ulong ownerId, Vector2 position, Vector2 velocity) {
		if (instance == null) return;
		ShipNetwork local = LocalShip();
		if (local == null || ownerId == local.PlayerId) return;
		Vector2 ship = local.transform.position;
		if (Vector2.Distance(position, ship) > BulletRange) return;

		projectileGoneAt = Time.time;
		projectileOwner = ownerId;
		projectilePosition = position;
		projectileVelocity = velocity;

		// The hit arrived first and is still waiting for this bullet.
		if (Time.time - pendingHitAt <= MatchWindow) {
			pendingHitAt = -10f;
			if (FindSource(ship, out Vector2 source)) instance.Show(source - ship);
		}
	}

	// Where the hit came from: the shooter if they are still around, otherwise the way the bullet came in.
	private static bool FindSource(Vector2 ship, out Vector2 source) {
		if (Time.time - projectileGoneAt <= MatchWindow) {
			source = SourceOf(projectileOwner, projectilePosition, projectileVelocity);
			return true;
		}

		ShipNetwork local = LocalShip();
		ulong me = local != null ? local.PlayerId : ulong.MaxValue;
		ProjectileBase closest = null;
		float best = BulletRange;
		foreach (ProjectileBase projectile in ProjectileBase.Active) {
			if (projectile == null || projectile.OwnerId == me) continue;
			float distance = Vector2.Distance(projectile.transform.position, ship);
			if (distance <= best) {
				best = distance;
				closest = projectile;
			}
		}
		if (closest != null) {
			Rigidbody2D body = closest.GetComponent<Rigidbody2D>();
			source = SourceOf(closest.OwnerId, closest.transform.position, body != null ? body.linearVelocity : Vector2.zero);
			return true;
		}

		ShipNetwork rammer = null;
		best = RamRange;
		foreach (ShipNetwork other in ShipNetwork.All) {
			if (other == null || other == local || !other.IsSpawned) continue;
			float distance = Vector2.Distance(other.transform.position, ship);
			if (distance <= best) {
				best = distance;
				rammer = other;
			}
		}
		source = rammer != null ? (Vector2)rammer.transform.position : Vector2.zero;
		return rammer != null;
	}

	private static Vector2 SourceOf(ulong ownerId, Vector2 position, Vector2 velocity) {
		ShipNetwork shooter = ShipNetwork.Find(ownerId);
		if (shooter != null && shooter.IsSpawned) return shooter.transform.position;
		// Mines and shooters that are gone: back along the bullet's path, or the bullet itself if it stood still.
		return velocity.sqrMagnitude > 0.01f ? position - velocity.normalized * 10f : position;
	}

	private static ShipNetwork LocalShip() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return null;
		return nm.LocalClient.PlayerObject.GetComponent<ShipNetwork>();
	}

	// ---- Drawing -------------------------------------------------------------------------------------------

	private void Show(Vector2 direction) {
		if (direction.sqrMagnitude < 0.0001f) return;
		direction.Normalize();

		// Reuse the oldest glow when all are busy.
		int slot = -1;
		for (int i = 0; i < glows.Count; i++) {
			if (!glows[i].gameObject.activeSelf) { slot = i; break; }
		}
		if (slot < 0 && glows.Count < MaxShown) {
			Image glow = PixelUI.NewRect(root, "HitGlow").gameObject.AddComponent<Image>();
			glow.sprite = glowSprite;
			glow.raycastTarget = false;
			glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			glow.rectTransform.pivot = new Vector2(0.5f, 1f); // the bright edge faces outward
			glow.rectTransform.sizeDelta = new Vector2(420f, 70f);
			glows.Add(glow);
			shownAt.Add(0f);
			slot = glows.Count - 1;
		}
		if (slot < 0) {
			slot = 0;
			for (int i = 1; i < shownAt.Count; i++) if (shownAt[i] < shownAt[slot]) slot = i;
		}

		// On the edge where a line from the middle of the screen in that direction leaves it.
		Vector2 half = root.rect.size / 2f - Vector2.one * EdgeInset;
		float reach = Mathf.Min(
			Mathf.Abs(direction.x) > 0.0001f ? half.x / Mathf.Abs(direction.x) : float.MaxValue,
			Mathf.Abs(direction.y) > 0.0001f ? half.y / Mathf.Abs(direction.y) : float.MaxValue);

		RectTransform rect = glows[slot].rectTransform;
		rect.anchoredPosition = direction * reach;
		rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f);
		rect.SetAsLastSibling();
		glows[slot].gameObject.SetActive(true);
		shownAt[slot] = Time.unscaledTime;
	}

	private void LateUpdate() {
		for (int i = 0; i < glows.Count; i++) {
			if (!glows[i].gameObject.activeSelf) continue;
			float age = (Time.unscaledTime - shownAt[i]) / ShowSeconds;
			if (age >= 1f || LocalShip() == null) {
				glows[i].gameObject.SetActive(false);
				continue;
			}
			// A quick flash, then a slow fade.
			float alpha = age < 0.1f ? 1f : 1f - (age - 0.1f) / 0.9f;
			glows[i].color = new Color(1f, 1f, 1f, alpha);
		}
	}

	// A wide pixel glow, brightest along its top edge and in the middle, fading down and to the sides.
	private static Sprite CreateGlowSprite() {
		const int width = 48;
		const int height = 8;
		Color32[] pixels = new Color32[width * height];
		for (int y = 0; y < height; y++) {
			for (int x = 0; x < width; x++) {
				float across = 1f - Mathf.Abs((x + 0.5f) / width * 2f - 1f);    // 1 in the middle
				float down = (y + 0.5f) / height;                               // 1 at the top
				float alpha = Mathf.Clamp01(Mathf.Pow(across, 0.6f) * down * down);
				alpha = Mathf.Round(alpha * 4f) / 4f; // a few hard steps, to match the pixel art
				pixels[y * width + x] = new Color32(0xff, 0x3a, 0x3a, (byte)(alpha * 230f));
			}
		}
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 1f), 100f);
	}
}
