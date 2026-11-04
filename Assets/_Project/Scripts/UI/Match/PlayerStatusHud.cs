using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// The local player's HUD during a match: health as one block per life (top-left), the dash stamina bar below it,
// a mini map of the arena (top-right) with every ship and pickup, and the kill feed under the mini map. MatchManager adds this to game scenes.
public class PlayerStatusHud : MonoBehaviour {
	public const float MiniMapWidth = 376f;
	private const int SortingOrder = 92; // above the on-screen controls (90), below the menus and result screen
	private const float MiniMapPixel = 4f; // UI units per arena tile on the mini map
	private const int MaxSegments = 6;
	// Labels (HP / PILOT, DASH) get a column of their own and the bars start after it, so a longer
	// translation ("LƯỚT", "PHI CÔNG") shrinks to fit instead of running into the bars.
	private const float LabelLeft = 24f;
	private const float LabelColumn = 140f;
	private const float BarsLeft = LabelLeft + LabelColumn + 12f;
	private const float PanelWidth = 500f; // three health blocks plus a shield block
	private const float ShipRefreshSeconds = 0.5f;

	private static readonly Color HealthColor = new Color32(0x4f, 0xd0, 0x7a, 255);
	private static readonly Color LostColor = new Color32(0x1a, 0x20, 0x33, 255);
	private static readonly Color PilotColor = new Color32(0xff, 0x9a, 0x2e, 255);

	// Red screen edges while you are on your last health point (Quick Match).
	private Image dangerVignette;

	// Health and dash
	private RectTransform statusPanel;
	private Image[] segments;
	private Image shieldSegment;
	private Image healthLabel;
	private Image dashFill;
	private RectTransform dashFillRect;
	private float dashInnerWidth;
	private Image stateText;
	private string shownState;

	private MatchMode mode = MatchMode.QuickMatch;
	private bool wasPilot;
	private float pilotStartedAt;

	// Mini map
	private RectTransform mapArea;
	private RawImage mapImage;
	private Vector2 worldMin;
	private Vector2 worldSize;
	private bool hasMap;
	private readonly List<Image> shipDots = new List<Image>();
	private readonly List<Image> pickupDots = new List<Image>();
	private readonly List<Vector3> pickupPositions = new List<Vector3>();
	private readonly List<Image> bulletDots = new List<Image>();
	private readonly List<Vector3> missilePositions = new List<Vector3>();
	private readonly List<Image> mineDots = new List<Image>();
	private readonly List<Vector3> minePositions = new List<Vector3>();
	private readonly List<bool> mineArmed = new List<bool>();
	private Sprite arrowSprite;
	private Image arenaOutline;
	private Image shotLine; // the laser / missile aim line while aiming with POWER

	// Kill feed
	private const int FeedLines = 5;
	private const float FeedSeconds = 4.5f;
	private RectTransform feedRoot;
	private const float FeedPixel = 3.5f;

	// One kill-feed line: killer, what happened, victim, each in the pixel font and its own colour.
	private class FeedLine {
		public GameObject root;
		public Image[] parts;
		public float hideAt;
	}
	private readonly List<FeedLine> feed = new List<FeedLine>();
	private ShipNetwork[] ships = new ShipNetwork[0];
	private float nextShipRefreshAt;
	private Sprite dotSprite;

	private void Awake() {
		RectTransform screen = PixelUI.CreateScreen(transform, "PlayerStatusCanvas", SortingOrder);
		BuildVignette(screen.parent);
		BuildStatusPanel(screen);
		BuildMiniMap(screen);
		BuildKillFeed(screen);
	}

	private void OnEnable() {
		MatchManager.StateChanged += OnStateChanged;
		MatchManager.KillHappened += OnKill;
	}

	private void OnDisable() {
		MatchManager.StateChanged -= OnStateChanged;
		MatchManager.KillHappened -= OnKill;
	}

	private void OnStateChanged(MatchSnapshot snapshot) {
		mode = snapshot.mode;
	}

	private void Update() {
		ShipController local = FindLocalShip();
		UpdateStatus(local);
		UpdateVignette(local);
		UpdateMiniMap(local);
		UpdateKillFeed();
	}

	// ---- Kill feed --------------------------------------------------------------------------------------------

	private void BuildKillFeed(RectTransform screen) {
		feedRoot = PixelUI.NewRect(screen, "KillFeed");
		// Right under the mini map (or the corner if this map has none).
		float top = hasMap ? -(30f + mapArea.parent.GetComponent<RectTransform>().sizeDelta.y + 12f) : -130f;
		PixelUI.Place(feedRoot, new Vector2(1f, 1f), new Vector2(-30f, top), new Vector2(700f, FeedLines * 48f));

		for (int i = 0; i < FeedLines; i++) {
			RectTransform line = PixelUI.NewRect(feedRoot, "FeedLine");
			PixelUI.Place(line, new Vector2(1f, 1f), new Vector2(0f, -i * 48f), new Vector2(700f, 44f));
			HorizontalLayoutGroup layout = line.gameObject.AddComponent<HorizontalLayoutGroup>();
			layout.childAlignment = TextAnchor.MiddleRight;
			layout.spacing = 12f;
			layout.childControlWidth = layout.childControlHeight = false;
			layout.childForceExpandWidth = layout.childForceExpandHeight = false;

			Image[] parts = new Image[3];
			for (int p = 0; p < parts.Length; p++) {
				parts[p] = PixelUI.PixelText(line, " ", FeedPixel, Color.white);
			}
			line.gameObject.SetActive(false);
			feed.Add(new FeedLine { root = line.gameObject, parts = parts });
		}
	}

	private void OnKill(ulong killerId, ulong victimId, KillKind kind) {
		MatchSnapshot snapshot = MatchManager.LatestSnapshot;
		string killer = NameOf(killerId, snapshot);
		string victim = NameOf(victimId, snapshot);

		// (text, colour) for the three parts of the line; empty parts are hidden.
		(string, Color)[] parts = kind switch {
			KillKind.Kill => new[] { (killer, NameColor(killerId)), ("\u00bb", PixelUI.Yellow), (victim, NameColor(victimId)) },
			KillKind.ShipDown => new[] { (killer, NameColor(killerId)), ("SHOT DOWN", PixelUI.Orange), (victim, NameColor(victimId)) },
			KillKind.Self => new[] { (victim, NameColor(victimId)), ("SELF-DESTRUCTED", PixelUI.Muted), ("", Color.white) },
			_ => new[] { (victim, NameColor(victimId)), ("WAS DESTROYED", PixelUI.Muted), ("", Color.white) }
		};

		// Newest at the top: the last line is reused for the new entry and moved to the front.
		FeedLine entry = feed[feed.Count - 1];
		feed.RemoveAt(feed.Count - 1);
		feed.Insert(0, entry);
		for (int i = 0; i < feed.Count; i++) {
			feed[i].root.transform.SetSiblingIndex(i);
			((RectTransform)feed[i].root.transform).anchoredPosition = new Vector2(0f, -i * 48f);
		}

		for (int p = 0; p < entry.parts.Length; p++) {
			(string text, Color color) = parts[p];
			entry.parts[p].gameObject.SetActive(!string.IsNullOrEmpty(text));
			if (!string.IsNullOrEmpty(text)) PixelUI.SetPixelText(entry.parts[p], text, FeedPixel, color, color);
		}
		entry.root.SetActive(true);
		entry.hideAt = Time.unscaledTime + FeedSeconds;
	}

	private static string NameOf(ulong playerId, MatchSnapshot snapshot) {
		return snapshot != null ? snapshot.NameOf(playerId) : Bots.DisplayName(playerId);
	}

	// You in cyan, everyone else in red.
	private static Color NameColor(ulong playerId) {
		NetworkManager nm = NetworkManager.Singleton;
		bool isLocal = nm != null && !Bots.IsBot(playerId) && playerId == nm.LocalClientId;
		return isLocal ? PixelUI.Cyan : new Color32(0xff, 0x80, 0x80, 255);
	}

	private void UpdateKillFeed() {
		foreach (FeedLine entry in feed) {
			if (entry.root.activeSelf && Time.unscaledTime >= entry.hideAt) entry.root.SetActive(false);
		}
	}

	private static ShipController FindLocalShip() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return null;
		return nm.LocalClient.PlayerObject.GetComponent<ShipController>();
	}

	// ---- Danger vignette ----------------------------------------------------------------------------------------

	private void BuildVignette(Transform canvas) {
		RectTransform rect = PixelUI.NewRect(canvas, "DangerVignette");
		PixelUI.Stretch(rect);
		rect.SetAsFirstSibling();
		dangerVignette = rect.gameObject.AddComponent<Image>();
		dangerVignette.raycastTarget = false;

		// Transparent in the middle, red toward the edges.
		const int width = 64;
		const int height = 36;
		Color32[] pixels = new Color32[width * height];
		for (int y = 0; y < height; y++) {
			for (int x = 0; x < width; x++) {
				float dx = (x + 0.5f) / width * 2f - 1f;
				float dy = (y + 0.5f) / height * 2f - 1f;
				// Only a thin band along the screen edges, so the middle of the screen stays clear.
				float edge = Mathf.Clamp01((Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) - 0.85f) / 0.15f);
				pixels[y * width + x] = new Color32(0xe0, 0x20, 0x20, (byte)(edge * edge * 150f));
			}
		}
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		dangerVignette.sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
		dangerVignette.enabled = false;
	}

	private void UpdateVignette(ShipController local) {
		bool lastLife = local != null && local.health != null && mode == MatchMode.QuickMatch
			&& local.health.CurrentHealth.Value == 1 && !local.health.IsPilot.Value;
		dangerVignette.enabled = lastLife;
		if (!lastLife) return;

		// A slow heartbeat pulse.
		float pulse = 0.45f + 0.3f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3f));
		dangerVignette.color = new Color(1f, 1f, 1f, pulse);
	}

	// ---- Health and dash --------------------------------------------------------------------------------------

	private void BuildStatusPanel(RectTransform screen) {
		Image panel = PixelUI.Frame(screen, "StatusPanel", new Color(0.09f, 0.12f, 0.2f, 0.85f), PixelUI.Border);
		statusPanel = panel.rectTransform;
		PixelUI.Place(statusPanel, new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(PanelWidth, 160f));
		panel.raycastTarget = false;

		healthLabel = PixelUI.PixelText(statusPanel, "HP", 4f, PixelUI.Text);
		PixelUI.Place(healthLabel.rectTransform, new Vector2(0f, 1f), new Vector2(LabelLeft, -30f), healthLabel.rectTransform.sizeDelta);

		segments = new Image[MaxSegments];
		for (int i = 0; i < MaxSegments; i++) {
			segments[i] = PixelUI.Frame(statusPanel, $"Life{i}", HealthColor, PixelUI.Edge);
			segments[i].raycastTarget = false;
			PixelUI.Place(segments[i].rectTransform, new Vector2(0f, 1f), new Vector2(BarsLeft + i * 86f, -24f), new Vector2(76f, 44f));
		}
		shieldSegment = PixelUI.Frame(statusPanel, "Shield", PixelUI.Cyan, PixelUI.Edge);
		shieldSegment.raycastTarget = false;

		Image dashLabel = PixelUI.PixelText(statusPanel, "DASH", 4f, PixelUI.Text);
		PixelUI.SetPixelTextFit(dashLabel, "DASH", 4f, LabelColumn, PixelUI.Text, PixelUI.Text);
		PixelUI.Place(dashLabel.rectTransform, new Vector2(0f, 1f), new Vector2(LabelLeft, -100f), dashLabel.rectTransform.sizeDelta);

		Image dashTrack = PixelUI.Frame(statusPanel, "DashTrack", PixelUI.Edge, PixelUI.Border);
		dashTrack.raycastTarget = false;
		float dashWidth = PanelWidth - BarsLeft - 24f;
		PixelUI.Place(dashTrack.rectTransform, new Vector2(0f, 1f), new Vector2(BarsLeft, -96f), new Vector2(dashWidth, 40f));
		dashInnerWidth = dashWidth - 24f;

		dashFillRect = PixelUI.NewRect(dashTrack.rectTransform, "DashFill");
		dashFillRect.anchorMin = new Vector2(0f, 0f);
		dashFillRect.anchorMax = new Vector2(0f, 1f);
		dashFillRect.pivot = new Vector2(0f, 0.5f);
		dashFillRect.offsetMin = new Vector2(12f, 12f);
		dashFillRect.offsetMax = new Vector2(12f + dashInnerWidth, -12f);
		dashFill = dashFillRect.gameObject.AddComponent<Image>();
		dashFill.raycastTarget = false;

		// Dividers split the bar into one segment per dash, so you can see how many dashes are left.
		for (int i = 1; i < ShipArcDash.DashesInFullBar; i++) {
			Image divider = PixelUI.NewRect(dashTrack.rectTransform, "DashDivider").gameObject.AddComponent<Image>();
			divider.color = PixelUI.Edge;
			divider.raycastTarget = false;
			RectTransform rect = divider.rectTransform;
			rect.anchorMin = new Vector2(0f, 0f);
			rect.anchorMax = new Vector2(0f, 1f);
			rect.pivot = new Vector2(0.5f, 0.5f);
			float x = 12f + dashInnerWidth * i / ShipArcDash.DashesInFullBar;
			rect.offsetMin = new Vector2(x - 3f, 6f);
			rect.offsetMax = new Vector2(x + 3f, -6f);
		}

		// Shown instead of the bars while there is no ship (respawning or out of the round).
		stateText = PixelUI.PixelText(statusPanel, "RESPAWNING", 5f, PixelUI.Yellow, PixelUI.Orange);
		PixelUI.Place(stateText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, stateText.rectTransform.sizeDelta);
		stateText.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		stateText.gameObject.SetActive(false);
	}

	private void UpdateStatus(ShipController local) {
		NetworkManager nm = NetworkManager.Singleton;
		bool connected = nm != null && nm.IsListening;
		statusPanel.gameObject.SetActive(connected);
		if (!connected) return;

		bool hasShip = local != null && local.health != null;
		SetBarsVisible(hasShip);
		if (!hasShip) {
			bool watching = CameraHandler.Instance != null && CameraHandler.Instance.SpectatingName != null;
			SetState(mode == MatchMode.Classic ? (watching ? "SPECTATING" : "ELIMINATED") : "RESPAWNING");
			wasPilot = false;
			return;
		}
		SetState(null);

		UpdateHealth(local);
		UpdateDash(local);
	}

	private void SetBarsVisible(bool visible) {
		for (int i = 0; i < statusPanel.childCount; i++) {
			Transform child = statusPanel.GetChild(i);
			if (child != stateText.transform) child.gameObject.SetActive(visible);
		}
	}

	private void SetState(string text) {
		stateText.gameObject.SetActive(text != null);
		if (text == null || text == shownState) return;
		shownState = text;
		PixelUI.SetPixelText(stateText, text, 5f, PixelUI.Yellow, PixelUI.Orange);
	}

	// One block per life; in Classic the single hull block becomes an orange pilot block that fills as the ship rebuilds.
	private void UpdateHealth(ShipController local) {
		Health health = local.health;
		bool pilot = health.IsPilot.Value;
		if (pilot && !wasPilot) pilotStartedAt = Time.time;
		wasPilot = pilot;

		int lives = mode == MatchMode.Classic ? MatchRules.ClassicHull : Mathf.Max(1, local.stats != null ? local.stats.maxHealth : health.MaxHealth);
		lives = Mathf.Min(lives, MaxSegments);
		int current = health.CurrentHealth.Value;

		for (int i = 0; i < MaxSegments; i++) {
			Image segment = segments[i];
			bool used = i < lives;
			segment.gameObject.SetActive(used);
			if (!used) continue;

			if (pilot) {
				// Pilot: the block fills from dark to orange over the recovery time.
				// Quantised to tenths: every distinct colour becomes a cached frame sprite, so keep the set small.
				float progress = Mathf.Floor(Mathf.Clamp01((Time.time - pilotStartedAt) / MatchRules.PilotRecoverySeconds) * 10f) / 10f;
				bool blink = Mathf.Repeat(Time.time * 4f, 1f) < 0.5f;
				PixelUI.ApplyFrame(segment, Color.Lerp(LostColor, PilotColor, progress), blink ? PilotColor : PixelUI.Edge);
			} else {
				PixelUI.ApplyFrame(segment, i < current ? HealthColor : LostColor, PixelUI.Edge);
			}
		}

		bool shielded = health.HasShield.Value;
		shieldSegment.gameObject.SetActive(shielded);
		if (shielded) {
			PixelUI.Place(shieldSegment.rectTransform, new Vector2(0f, 1f), new Vector2(BarsLeft + lives * 86f, -24f), new Vector2(44f, 44f));
		}

		PixelUI.SetPixelTextFit(healthLabel, pilot ? "PILOT" : "HP", 4f, LabelColumn, pilot ? PilotColor : PixelUI.Text, pilot ? PilotColor : PixelUI.Text);
	}

	// The ArcDash stamina bar: yellow when full, cyan while it can start a dash, grey when too low to start one.
	private void UpdateDash(ShipController local) {
		ShipArcDash arcDash = local.abilities != null ? local.abilities.arcDash : null;
		if (arcDash == null) return;

		float stamina = arcDash.Energy;
		bool pilot = local.health != null && local.health.IsPilot.Value;
		dashFillRect.offsetMax = new Vector2(12f + dashInnerWidth * stamina, -12f);
		dashFill.color = pilot || !arcDash.CanStart ? PixelUI.Muted : stamina >= 1f ? PixelUI.Yellow : PixelUI.Cyan;
	}

	// ---- Mini map ---------------------------------------------------------------------------------------------

	private void BuildMiniMap(RectTransform screen) {
		Image frame = PixelUI.Frame(screen, "MiniMap", new Color(0.04f, 0.06f, 0.11f, 0.85f), PixelUI.Border);
		frame.raycastTarget = false;
		RectTransform rect = frame.rectTransform;

		Tilemap walls = null;
		foreach (Tilemap tilemap in FindObjectsByType<Tilemap>(FindObjectsSortMode.None)) {
			if (tilemap.name == "Wall") {
				walls = tilemap;
				break;
			}
		}

		Vector2Int tiles = new Vector2Int(86, 46);
		if (walls != null && MapDecorator.TryGetWallBounds(walls, out BoundsInt bounds)) {
			tiles = new Vector2Int(bounds.size.x, bounds.size.y);
			worldMin = walls.CellToWorld(bounds.min);
			worldSize = (Vector2)(walls.CellToWorld(bounds.max) - walls.CellToWorld(bounds.min));
			hasMap = true;

			Color32 wall = new Color32(0x3c, 0x4a, 0x70, 255);
			Color32 floor = new Color32(0, 0, 0, 0);
			Color32[] pixels = new Color32[tiles.x * tiles.y];
			for (int y = 0; y < tiles.y; y++) {
				for (int x = 0; x < tiles.x; x++) {
					bool isWall = walls.HasTile(new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0));
					pixels[y * tiles.x + x] = isWall ? wall : floor;
				}
			}
			Texture2D texture = new Texture2D(tiles.x, tiles.y, TextureFormat.RGBA32, false) {
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
			texture.SetPixels32(pixels);
			texture.Apply();

			mapArea = PixelUI.NewRect(rect, "Area");
			mapImage = mapArea.gameObject.AddComponent<RawImage>();
			mapImage.texture = texture;
			mapImage.raycastTarget = false;
		}

		Vector2 inner = new Vector2(tiles.x, tiles.y) * MiniMapPixel;
		PixelUI.Place(rect, new Vector2(1f, 1f), new Vector2(-30f, -30f), inner + new Vector2(32f, 32f));
		if (mapArea != null) PixelUI.Place(mapArea, new Vector2(0.5f, 0.5f), Vector2.zero, inner);
		mapArea?.SetAsLastSibling();
		if (!hasMap) frame.gameObject.SetActive(false);

		dotSprite = CreateDotSprite();
		arrowSprite = CreateArrowSprite();

		if (mapArea != null) {
			arenaOutline = PixelUI.NewRect(mapArea, "ArenaOutline").gameObject.AddComponent<Image>();
			PixelUI.ApplyFrame(arenaOutline, Color.clear, PixelUI.Orange);
			arenaOutline.pixelsPerUnitMultiplier = 1f; // a thin line at mini-map scale
			arenaOutline.raycastTarget = false;
			arenaOutline.gameObject.SetActive(false);
		}
	}

	private void UpdateMiniMap(ShipController local) {
		if (!hasMap) return;

		NetworkManager nm = NetworkManager.Singleton;
		bool connected = nm != null && nm.IsListening;
		mapArea.parent.gameObject.SetActive(connected);
		if (!connected) return;

		if (Time.unscaledTime >= nextShipRefreshAt) {
			nextShipRefreshAt = Time.unscaledTime + ShipRefreshSeconds;
			ships = FindObjectsByType<ShipNetwork>(FindObjectsSortMode.None);
		}

		// The arena fences, when the arena has been shrunk for a small match.
		bool shrunk = ArenaBounds.CurrentScale < 0.999f;
		arenaOutline.gameObject.SetActive(shrunk);
		if (shrunk) {
			Rect area = ArenaBounds.Current;
			RectTransform outline = arenaOutline.rectTransform;
			outline.anchorMin = new Vector2((area.xMin - worldMin.x) / worldSize.x, (area.yMin - worldMin.y) / worldSize.y);
			outline.anchorMax = new Vector2((area.xMax - worldMin.x) / worldSize.x, (area.yMax - worldMin.y) / worldSize.y);
			outline.offsetMin = outline.offsetMax = Vector2.zero;
		}

		// Bullets as tiny white dots and missiles as orange ones, under the ships.
		int used = 0;
		foreach (ProjectileBase projectile in ProjectileBase.Active) {
			if (projectile == null || !projectile.IsSpawned) continue;
			PlaceDot(bulletDots, used++, projectile.transform.position, 6f, Color.white, dotSprite, 0f);
		}
		if (ItemSystem.Instance != null) {
			ItemSystem.Instance.GetMissilePositions(missilePositions);
			foreach (Vector3 position in missilePositions) {
				PlaceDot(bulletDots, used++, position, 9f, PixelUI.Orange, dotSprite, 0f);
			}
		}
		HideFrom(bulletDots, used);

		// Ships as arrows that point where each ship faces: you in cyan (drawn last, on top), everyone else in red,
		// pilots smaller and in orange.
		used = 0;
		ShipNetwork localNetwork = local != null ? local.GetComponent<ShipNetwork>() : null;
		foreach (ShipNetwork ship in ships) {
			if (ship == null || !ship.IsSpawned || ship == localNetwork) continue;
			ShipController controller = ship.GetComponent<ShipController>();
			bool pilot = controller != null && controller.health != null && controller.health.IsPilot.Value;
			PlaceDot(shipDots, used++, ship.transform.position, pilot ? 14f : 20f, pilot ? PilotColor : PixelUI.Red,
				arrowSprite, ship.transform.eulerAngles.z);
		}
		if (localNetwork != null) {
			PlaceDot(shipDots, used++, localNetwork.transform.position, 24f, PixelUI.Cyan, arrowSprite, localNetwork.transform.eulerAngles.z);
		}
		HideFrom(shipDots, used);

		UpdateShotLine();

		// Mines in red: dim while arming, blinking once armed, so players can steer around them.
		used = 0;
		if (ItemSystem.Instance != null) {
			ItemSystem.Instance.GetMines(minePositions, mineArmed);
			bool blinkOn = Mathf.Repeat(Time.unscaledTime * 3f, 1f) < 0.6f;
			for (int i = 0; i < minePositions.Count; i++) {
				Color color = !mineArmed[i] ? new Color(PixelUI.Red.r, PixelUI.Red.g, PixelUI.Red.b, 0.45f)
					: blinkOn ? PixelUI.Red : new Color(1f, 0.75f, 0.75f, 1f);
				PlaceDot(mineDots, used++, minePositions[i], 12f, color, dotSprite, 0f);
			}
		}
		HideFrom(mineDots, used);

		// Pickups as small yellow dots.
		used = 0;
		if (ItemSystem.Instance != null) {
			ItemSystem.Instance.GetPickupPositions(pickupPositions);
			foreach (Vector3 position in pickupPositions) {
				PlaceDot(pickupDots, used++, position, 8f, PixelUI.Yellow, dotSprite, 0f);
			}
		}
		HideFrom(pickupDots, used);
	}

	// The aim line for a laser or missile, the same one drawn in the arena (it stops at walls and turns red on a
	// ship), so you can line up a shot at someone off screen.
	private void UpdateShotLine() {
		if (shotLine == null) {
			shotLine = PixelUI.NewRect(mapArea, "ShotLine").gameObject.AddComponent<Image>();
			shotLine.raycastTarget = false;
		}
		shotLine.gameObject.SetActive(ShipAimGuide.ShotShown);
		if (!ShipAimGuide.ShotShown) return;

		Vector2 scale = new Vector2(mapArea.rect.width / worldSize.x, mapArea.rect.height / worldSize.y);
		Vector2 delta = Vector2.Scale(ShipAimGuide.ShotTo - ShipAimGuide.ShotFrom, scale);
		RectTransform rect = shotLine.rectTransform;
		rect.anchorMin = rect.anchorMax = new Vector2(
			Mathf.Clamp01((ShipAimGuide.ShotFrom.x - worldMin.x) / worldSize.x),
			Mathf.Clamp01((ShipAimGuide.ShotFrom.y - worldMin.y) / worldSize.y));
		rect.pivot = new Vector2(0f, 0.5f);
		rect.anchoredPosition = Vector2.zero;
		rect.sizeDelta = new Vector2(delta.magnitude, 3f);
		rect.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
		shotLine.color = ShipAimGuide.ShotOnTarget ? PixelUI.Red : PixelUI.Yellow;
		// Under the ship arrows, so your own arrow still shows where the line starts.
		rect.SetSiblingIndex(Mathf.Max(0, mapArea.childCount - shipDots.Count - 1));
	}

	private void PlaceDot(List<Image> pool, int index, Vector3 worldPosition, float size, Color color, Sprite sprite, float rotation) {
		while (pool.Count <= index) {
			Image created = PixelUI.NewRect(mapArea, "Dot").gameObject.AddComponent<Image>();
			created.raycastTarget = false;
			pool.Add(created);
		}

		Image dot = pool[index];
		dot.gameObject.SetActive(true);
		dot.sprite = sprite;
		dot.rectTransform.localEulerAngles = new Vector3(0f, 0f, rotation);
		// Ships sit above pickups and bullets.
		if (pool == shipDots) dot.transform.SetAsLastSibling();

		Vector2 normalized = new Vector2(
			Mathf.Clamp01((worldPosition.x - worldMin.x) / worldSize.x),
			Mathf.Clamp01((worldPosition.y - worldMin.y) / worldSize.y));
		RectTransform rect = dot.rectTransform;
		rect.anchorMin = rect.anchorMax = normalized;
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = Vector2.zero;
		rect.sizeDelta = new Vector2(size, size);
		dot.color = color;
	}

	private static void HideFrom(List<Image> pool, int firstUnused) {
		for (int i = firstUnused; i < pool.Count; i++) pool[i].gameObject.SetActive(false);
	}

	// A pixel arrow pointing up (the way a ship with no rotation faces), with a dark outline, tinted per ship.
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

	// A tiny pixel diamond with a dark outline, tinted per dot.
	private static Sprite CreateDotSprite() {
		string[] rows = {
			"..##..",
			".#WW#.",
			"#WWWW#",
			"#WWWW#",
			".#WW#.",
			"..##..",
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
