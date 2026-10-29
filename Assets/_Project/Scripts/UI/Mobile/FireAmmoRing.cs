using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

// Bullets left, drawn as pips in an arc over the FIRE button (where the player's thumb and eyes already are).
// Loaded bullets are bright, spent ones dark, and the next one fills up like a clock while it reloads.
// With no bullets left the button greys out. MobileControls adds this to the FIRE button.
public class FireAmmoRing : MonoBehaviour {
	private const float PipSize = 34f;
	private const float Gap = 22f;           // between the button edge and the pips
	private const float ArcFrom = 150f;      // degrees, 0 = right, 90 = straight up
	private const float ArcTo = 30f;
	private static readonly Color Loaded = PixelUI.Yellow;
	private static readonly Color Spent = new Color(0.13f, 0.16f, 0.24f, 0.95f);
	private static readonly Color EmptyTint = new Color(0.55f, 0.55f, 0.6f, 1f);

	private static Sprite pipSprite;

	private RectTransform rect;
	private Image buttonImage;
	private readonly List<Image> pips = new List<Image>();
	private readonly List<Image> fills = new List<Image>();
	private GameObject pipRoot;

	private ShipCombat combat;
	private int lastAmmo = -1;
	private float reloadStartedAt;
	private bool tinted;

	private void Awake() {
		rect = (RectTransform)transform;
		buttonImage = GetComponent<Image>();
		pipRoot = PixelUI.NewRect(rect, "AmmoPips").gameObject;
		RectTransform root = (RectTransform)pipRoot.transform;
		root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
		root.sizeDelta = Vector2.zero;
	}

	private void Update() {
		combat = FindLocalCombat(combat);
		bool show = combat != null && combat.MaxAmmo > 0 && !combat.IsPilot;
		pipRoot.SetActive(show);
		if (!show) {
			SetTint(false);
			return;
		}

		int max = combat.MaxAmmo;
		int ammo = Mathf.Clamp(combat.Ammo.Value, 0, max);
		if (pips.Count != max) BuildPips(max);

		// The host keeps the reload clock; here it restarts whenever a bullet comes back, or when the first one is fired.
		if (lastAmmo >= 0 && (ammo > lastAmmo || (lastAmmo == max && ammo < max))) reloadStartedAt = Time.time;
		lastAmmo = ammo;
		float progress = ammo < max ? Mathf.Clamp01((Time.time - reloadStartedAt) / Mathf.Max(0.05f, combat.ReloadSeconds)) : 0f;

		for (int i = 0; i < max; i++) {
			pips[i].color = i < ammo ? Loaded : Spent;
			bool reloading = i == ammo && ammo < max;
			fills[i].enabled = reloading;
			if (reloading) fills[i].fillAmount = progress;
		}

		SetTint(ammo == 0);
	}

	private void SetTint(bool empty) {
		if (MobileControls.IsEditing) {
			tinted = false;
			return;
		}
		if (empty == tinted) return;
		tinted = empty;
		buttonImage.color = empty ? EmptyTint : Color.white;
	}

	private void BuildPips(int count) {
		foreach (Image pip in pips) Destroy(pip.gameObject);
		pips.Clear();
		fills.Clear();

		float radius = rect.sizeDelta.x / 2f + Gap;
		for (int i = 0; i < count; i++) {
			// Bullets are used from the right end of the arc, so the leftmost pip is the last one to go.
			float t = count == 1 ? 0.5f : i / (float)(count - 1);
			float angle = Mathf.Lerp(ArcFrom, ArcTo, t) * Mathf.Deg2Rad;

			Image pip = PixelUI.NewRect(pipRoot.transform, $"Pip{i}").gameObject.AddComponent<Image>();
			pip.sprite = PipSprite();
			pip.raycastTarget = false;
			RectTransform pipRect = pip.rectTransform;
			pipRect.anchorMin = pipRect.anchorMax = new Vector2(0.5f, 0.5f);
			pipRect.sizeDelta = new Vector2(PipSize, PipSize);
			pipRect.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

			Image fill = PixelUI.NewRect(pipRect, "Reload").gameObject.AddComponent<Image>();
			fill.sprite = PipSprite();
			fill.color = Color.Lerp(Loaded, Color.white, 0.2f);
			fill.raycastTarget = false;
			fill.type = Image.Type.Filled;
			fill.fillMethod = Image.FillMethod.Radial360;
			fill.fillOrigin = (int)Image.Origin360.Top;
			fill.fillClockwise = true;
			PixelUI.Stretch(fill.rectTransform, 4f);

			pips.Add(pip);
			fills.Add(fill);
		}
	}

	private static ShipCombat FindLocalCombat(ShipCombat current) {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return null;
		if (current != null && current.NetworkObject == nm.LocalClient.PlayerObject) return current;
		return nm.LocalClient.PlayerObject.GetComponentInChildren<ShipCombat>();
	}

	// A small disc with a dark outline, white so it can be tinted.
	private static Sprite PipSprite() {
		if (pipSprite != null) return pipSprite;

		const int size = 9;
		float centre = (size - 1) / 2f;
		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float distance = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre));
				pixels[y * size + x] = distance > size / 2f ? new Color32(0, 0, 0, 0)
					: distance > size / 2f - 1.2f ? (Color32)PixelUI.Edge
					: new Color32(255, 255, 255, 255);
			}
		}
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		pipSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
		return pipSprite;
	}
}
