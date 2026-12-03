using System.Collections.Generic;
using UnityEngine;

// The pilot's name above every ship in the pixel font, with one health pip per hull point under it, so you
// can see how close a rival is to going down. It stays upright and above the ship whichever way the ship
// turns. ShipNetwork adds it on every machine.
public class ShipNameTag : MonoBehaviour {
	private const float HeightAbove = 1.05f;
	private const float PipsBelowName = 0.32f;
	private const float WorldUnitsPerFontPixel = 0.045f;

	private static readonly Dictionary<int, Sprite> pipSprites = new Dictionary<int, Sprite>();

	private ShipNetwork ship;
	private ShipController controller;
	private SpriteRenderer label;
	private SpriteRenderer pips;
	private BotBrain brain; // only on the host, where bots think
	private string shownText;
	private int shownPips = -1;

	private void Awake() {
		ship = GetComponent<ShipNetwork>();
		controller = GetComponent<ShipController>();
		brain = GetComponent<BotBrain>();

		label = CreateRenderer("NameTag");
		pips = CreateRenderer("HealthPips");
	}

	private SpriteRenderer CreateRenderer(string name) {
		GameObject go = new GameObject(name);
		go.transform.SetParent(transform, false);
		SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
		renderer.sortingOrder = 20;
		// Font sprites are 100 pixels per unit; scale so one font pixel is about the size of a ship pixel.
		go.transform.localScale = Vector3.one * (WorldUnitsPerFontPixel * 100f);
		return renderer;
	}

	private void LateUpdate() {
		if (ship == null || label == null) return;

		Vector3 above = transform.position + Vector3.up * HeightAbove;
		label.transform.SetPositionAndRotation(above, Quaternion.identity);
		pips.transform.SetPositionAndRotation(above + Vector3.down * PipsBelowName, Quaternion.identity);

		string text = ship.PlayerName;
		// Development builds and the editor show each bot's current state on the host (FR-21 state overlay),
		// so the AI can be explained during the demo: ROAM, CHASE, ATTACK, EVADE, COLLECT, RELOAD.
		if (BotBrain.ShowStates && ship.IsBot) {
			if (brain == null) brain = GetComponent<BotBrain>();
			if (brain != null) text = $"{text} {brain.State.ToString().ToUpperInvariant()}";
		}
		if (text != shownText) {
			shownText = text;
			// White text, tinted per player below (the dark outline stays dark when tinted).
			label.sprite = PixelFont.Render(text, Color.white);
		}
		// You in cyan, bots grey, everyone else white.
		label.color = ship.IsOwner && !ship.IsBot ? PixelUI.Cyan : ship.IsBot ? PixelUI.Muted : PixelUI.Text;

		UpdatePips();
	}

	// Pips are hidden for an ejected pilot (it has its own look and dies to one hit anyway).
	private void UpdatePips() {
		Health health = controller != null ? controller.health : null;
		if (health == null || health.IsPilot.Value) {
			pips.enabled = false;
			return;
		}
		pips.enabled = true;

		MatchSnapshot snapshot = MatchManager.LatestSnapshot;
		bool classic = snapshot != null ? snapshot.mode == MatchMode.Classic : MatchRules.Mode == MatchMode.Classic;
		int max = Mathf.Clamp(classic ? MatchRules.ClassicHull : Mathf.Max(health.MaxHealth, health.CurrentHealth.Value), 1, 9);
		int current = Mathf.Clamp(health.CurrentHealth.Value, 0, max);
		int key = max * 10 + current;
		if (key == shownPips) return;
		shownPips = key;
		pips.sprite = PipSprite(current, max);
	}

	// A row of square pips: green while healthy, red on the last one, dark when lost. Same pixel scale as the font.
	private static Sprite PipSprite(int current, int max) {
		int key = max * 10 + current;
		if (pipSprites.TryGetValue(key, out Sprite cached) && cached != null) return cached;

		const int pip = 4;   // inner size
		const int step = pip + 3;
		int width = max * step + 1;
		int height = pip + 2;
		Color32 clear = new Color32(0, 0, 0, 0);
		Color32 edge = PixelUI.Edge;
		Color32 full = current <= 1 ? (Color32)PixelUI.Red : (Color32)PixelUI.Green;
		Color32 lost = new Color32(0x2a, 0x30, 0x40, 255);

		Color32[] pixels = new Color32[width * height];
		for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;
		for (int p = 0; p < max; p++) {
			int x0 = p * step + 1;
			for (int y = 0; y < height; y++) {
				for (int x = x0 - 1; x <= x0 + pip; x++) {
					bool border = y == 0 || y == height - 1 || x == x0 - 1 || x == x0 + pip;
					pixels[y * width + x] = border ? edge : p < current ? full : lost;
				}
			}
		}

		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
		pipSprites[key] = sprite;
		return sprite;
	}
}
