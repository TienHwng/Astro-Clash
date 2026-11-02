using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Arrows on the screen edge: a red one toward the nearest enemy when it is off screen, and small yellow
// warnings for bullets and missiles coming at your ship from outside the view. MatchManager adds this.
public class EdgeIndicators : MonoBehaviour {
	private const int SortingOrder = 91; // just above the on-screen controls
	private const float EdgeInset = 0.045f;   // how far from the screen edge the arrows sit (fraction of the screen)
	private const float WarnRange = 30f;      // only bullets this close are worth a warning
	private const float WarnAngle = 18f;      // degrees: how directly a bullet must be heading at you
	private const int MaxWarnings = 4;

	private RectTransform root;
	private Image enemyArrow;
	private readonly List<Image> warnings = new List<Image>();
	private readonly List<Vector3> missilePositions = new List<Vector3>();
	private Sprite arrowSprite;
	private ShipNetwork[] ships = new ShipNetwork[0];
	private float nextShipRefreshAt;

	private void Awake() {
		RectTransform screen = PixelUI.CreateScreen(transform, "EdgeIndicatorCanvas", SortingOrder);
		root = (RectTransform)screen.parent; // the whole screen, not just the safe area
		arrowSprite = CreateArrowSprite();
		enemyArrow = CreateArrow(46f);
	}

	private Image CreateArrow(float size) {
		Image image = PixelUI.NewRect(root, "EdgeArrow").gameObject.AddComponent<Image>();
		image.sprite = arrowSprite;
		image.raycastTarget = false;
		image.rectTransform.sizeDelta = new Vector2(size, size);
		image.gameObject.SetActive(false);
		return image;
	}

	private void LateUpdate() {
		Camera camera = Camera.main;
		ShipNetwork local = LocalShip();
		if (camera == null || local == null) {
			enemyArrow.gameObject.SetActive(false);
			HideWarnings(0);
			return;
		}

		if (Time.unscaledTime >= nextShipRefreshAt) {
			nextShipRefreshAt = Time.unscaledTime + 0.5f;
			ships = FindObjectsByType<ShipNetwork>(FindObjectsSortMode.None);
		}

		Vector2 me = local.transform.position;
		UpdateEnemyArrow(camera, local, me);
		UpdateWarnings(camera, me);
	}

	private static ShipNetwork LocalShip() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return null;
		return nm.LocalClient.PlayerObject.GetComponent<ShipNetwork>();
	}

	private void UpdateEnemyArrow(Camera camera, ShipNetwork local, Vector2 me) {
		ShipNetwork nearest = null;
		float best = float.MaxValue;
		foreach (ShipNetwork ship in ships) {
			if (ship == null || !ship.IsSpawned || ship == local) continue;
			float distance = Vector2.Distance(me, ship.transform.position);
			if (distance < best) {
				best = distance;
				nearest = ship;
			}
		}

		bool show = nearest != null && PlaceOnEdge(enemyArrow, camera, nearest.transform.position);
		enemyArrow.gameObject.SetActive(show);
		if (show) enemyArrow.color = PixelUI.Red;
	}

	private void UpdateWarnings(Camera camera, Vector2 me) {
		int used = 0;

		foreach (ProjectileBase projectile in ProjectileBase.Active) {
			if (used >= MaxWarnings) break;
			if (projectile == null || !projectile.IsSpawned) continue;
			Rigidbody2D body = projectile.GetComponent<Rigidbody2D>();
			if (body == null) continue;
			if (TryWarn(camera, me, projectile.transform.position, body.linearVelocity, ref used)) continue;
		}

		if (ItemSystem.Instance != null) {
			ItemSystem.Instance.GetMissileHeadings(missilePositions, missileHeadings);
			for (int i = 0; i < missilePositions.Count && used < MaxWarnings; i++) {
				TryWarn(camera, me, missilePositions[i], missileHeadings[i], ref used);
			}
		}

		HideWarnings(used);
	}

	private readonly List<Vector2> missileHeadings = new List<Vector2>();

	// A warning for something off screen, within range, and heading almost straight at the ship.
	private bool TryWarn(Camera camera, Vector2 me, Vector2 position, Vector2 velocity, ref int used) {
		Vector2 toMe = me - position;
		if (toMe.magnitude > WarnRange || velocity.sqrMagnitude < 0.01f) return false;
		if (Vector2.Angle(velocity, toMe) > WarnAngle) return false;

		while (warnings.Count <= used) warnings.Add(CreateArrow(30f));
		Image arrow = warnings[used];
		if (!PlaceOnEdge(arrow, camera, position)) return false;

		arrow.gameObject.SetActive(true);
		// Blink so it catches the eye.
		arrow.color = Mathf.Repeat(Time.unscaledTime * 6f, 1f) < 0.5f ? PixelUI.Yellow : PixelUI.Orange;
		used++;
		return true;
	}

	private void HideWarnings(int firstUnused) {
		for (int i = firstUnused; i < warnings.Count; i++) warnings[i].gameObject.SetActive(false);
	}

	// Puts the arrow on the screen edge in the direction of `world`, pointing at it.
	// Returns false (and places nothing) when the point is already on screen.
	private static bool PlaceOnEdge(Image arrow, Camera camera, Vector3 world) {
		Vector3 viewport = camera.WorldToViewportPoint(world);
		bool onScreen = viewport.x > 0f && viewport.x < 1f && viewport.y > 0f && viewport.y < 1f;
		if (onScreen) return false;

		Vector2 fromCentre = new Vector2(viewport.x - 0.5f, viewport.y - 0.5f);
		float limit = 0.5f - EdgeInset;
		float scale = Mathf.Min(limit / Mathf.Max(0.0001f, Mathf.Abs(fromCentre.x)), limit / Mathf.Max(0.0001f, Mathf.Abs(fromCentre.y)));
		Vector2 edge = new Vector2(0.5f, 0.5f) + fromCentre * scale;

		RectTransform rect = arrow.rectTransform;
		rect.anchorMin = rect.anchorMax = edge;
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = Vector2.zero;
		// Point the arrow outward, using real screen proportions for the angle.
		float angle = Mathf.Atan2(fromCentre.y * Screen.height, fromCentre.x * Screen.width) * Mathf.Rad2Deg - 90f;
		rect.localEulerAngles = new Vector3(0f, 0f, angle);
		return true;
	}

	// The same pixel arrow as the mini map, pointing up before rotation.
	private static Sprite CreateArrowSprite() {
		string[] rows = {
			"...##...",
			"..#WW#..",
			"..#WW#..",
			".#WWWW#.",
			".#WWWW#.",
			"#WWWWWW#",
			"#WW##WW#",
			"###..###",
		};
		int size = rows.Length;
		Color32[] pixels = new Color32[size * size];
		for (int row = 0; row < size; row++) {
			for (int x = 0; x < size; x++) {
				char c = rows[row][x];
				pixels[(size - 1 - row) * size + x] = c == '#' ? new Color32(0x0a, 0x0d, 0x17, 255) : c == 'W' ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
	}
}
