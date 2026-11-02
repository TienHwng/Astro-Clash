using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Pixel-art look for the arena, drawn in code so it needs no extra assets or scene changes:
// metal wall tiles with a cyan trim on the exposed edges, a paneled floor, a starfield behind the arena
// and a landing pad at every spawn point. It is added automatically to scenes that have a tilemap named "Wall".
// All art is 32 pixels per world unit, the same density as the ship sprites.
public class MapDecorator : MonoBehaviour {
	private const string WallTilemapName = "Wall";
	private const string SpawnRootName = "SpawnPoints";
	private const int PixelsPerUnit = 32;
	private const int TileSize = 32;
	private const int StarfieldMargin = 40;

	private static readonly Color32 Outline = new Color32(0x10, 0x14, 0x20, 255);
	private static readonly Color32 Trim = new Color32(0x4f, 0xc3, 0xe6, 255);
	private static readonly Color32 Highlight = new Color32(0x9a, 0xae, 0xcf, 255);
	private static readonly Color32 SteelBase = new Color32(0x3a, 0x45, 0x60, 255);
	private static readonly Color32 SteelDark = new Color32(0x2b, 0x33, 0x4a, 255);
	private static readonly Color32 SteelLight = new Color32(0x4d, 0x5b, 0x7d, 255);
	private static readonly Color32 Seam = new Color32(0x1f, 0x26, 0x38, 255);
	private static readonly Color32 Rivet = new Color32(0x7a, 0x8c, 0xb0, 255);

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
		TryDecorate();
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		TryDecorate();
	}

	private static void TryDecorate() {
		if (FindFirstObjectByType<MapDecorator>() != null) return;

		foreach (Tilemap tilemap in FindObjectsByType<Tilemap>(FindObjectsSortMode.None)) {
			if (tilemap.name != WallTilemapName) continue;

			new GameObject("MapDecorator").AddComponent<MapDecorator>().Decorate(tilemap);
			return;
		}
	}

	private static MapDecorator instance;
	private readonly System.Collections.Generic.List<(Transform spawn, Transform pad)> spawnPads =
		new System.Collections.Generic.List<(Transform, Transform)>();

	private void OnDestroy() {
		if (instance == this) instance = null;
	}

	// Puts every landing pad where ships spawn right now (see ArenaBounds.SpawnPositionFor), which moves
	// them in when the arena shrinks for a small match.
	public static void PlaceSpawnPads() {
		if (instance == null) return;
		foreach ((Transform spawn, Transform pad) in instance.spawnPads) {
			if (spawn == null || pad == null) continue;
			Vector2 position = ArenaBounds.SpawnPositionFor(spawn.position);
			pad.position = new Vector3(position.x, position.y, 0f);
		}
	}

	private void Decorate(Tilemap walls) {
		instance = this;
		MakeWallsSolid(walls);
		if (!TryGetWallBounds(walls, out BoundsInt bounds)) return;

		DecorateWalls(walls, bounds);
		CreateFloor(walls, bounds);
		CreateStarfield(walls, bounds);
		CreateSpawnPads();
	}

	// The scenes build the wall collider as outlines only: a ship pushed inside a block (an ArcDash moves the
	// ship straight to each point of its circle) was then held in by the outline from the inside and stuck for good,
	// and overlap checks such as ArenaBounds.IsClear did not see the inside of a block. Solid polygons fix both:
	// physics pushes an overlapping ship back out. Done on every machine, so collisions stay the same everywhere.
	private static void MakeWallsSolid(Tilemap walls) {
		CompositeCollider2D composite = walls.GetComponent<CompositeCollider2D>();
		if (composite == null || composite.geometryType == CompositeCollider2D.GeometryType.Polygons) return;
		composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
		composite.GenerateGeometry();
	}

	// The serialized bounds can be stale, so measure the cells that really hold a tile.
	internal static bool TryGetWallBounds(Tilemap walls, out BoundsInt bounds) {
		bool found = false;
		Vector3Int min = Vector3Int.zero;
		Vector3Int max = Vector3Int.zero;

		foreach (Vector3Int cell in walls.cellBounds.allPositionsWithin) {
			if (!walls.HasTile(cell)) continue;

			if (!found) {
				min = max = cell;
				found = true;
			} else {
				min = Vector3Int.Min(min, cell);
				max = Vector3Int.Max(max, cell);
			}
		}

		bounds = new BoundsInt(min, max - min + Vector3Int.one);
		return found;
	}

	// ---- Walls -------------------------------------------------------------------------------------------------

	private static void DecorateWalls(Tilemap walls, BoundsInt bounds) {
		// One tile per combination of "which neighbours are walls", so only exposed edges get the trim.
		Tile[] tiles = new Tile[16];
		for (int mask = 0; mask < tiles.Length; mask++) {
			Tile tile = ScriptableObject.CreateInstance<Tile>();
			tile.sprite = CreateWallSprite(mask);
			tile.colliderType = Tile.ColliderType.Grid;
			tiles[mask] = tile;
		}

		foreach (Vector3Int cell in bounds.allPositionsWithin) {
			if (!walls.HasTile(cell)) continue;

			int mask = 0;
			if (walls.HasTile(cell + Vector3Int.up)) mask |= 1;
			if (walls.HasTile(cell + Vector3Int.right)) mask |= 2;
			if (walls.HasTile(cell + Vector3Int.down)) mask |= 4;
			if (walls.HasTile(cell + Vector3Int.left)) mask |= 8;
			walls.SetTile(cell, tiles[mask]);
		}
	}

	// mask bits: 1 = wall above, 2 = wall to the right, 4 = wall below, 8 = wall to the left.
	private static Sprite CreateWallSprite(int mask) {
		bool up = (mask & 1) != 0;
		bool right = (mask & 2) != 0;
		bool down = (mask & 4) != 0;
		bool left = (mask & 8) != 0;

		Color32[] pixels = new Color32[TileSize * TileSize];
		for (int y = 0; y < TileSize; y++) {
			for (int x = 0; x < TileSize; x++) {
				int fromTop = TileSize - 1 - y;
				int fromRight = TileSize - 1 - x;

				Color32 color = SteelBase;
				uint noise = Hash(x, y) % 100;
				if (noise < 5) color = SteelDark;
				else if (noise < 9) color = SteelLight;

				// Depth into an exposed (non-wall) edge: outline, cyan trim, then a light bevel.
				int edge = int.MaxValue;
				if (!up) edge = Mathf.Min(edge, fromTop);
				if (!down) edge = Mathf.Min(edge, y);
				if (!left) edge = Mathf.Min(edge, x);
				if (!right) edge = Mathf.Min(edge, fromRight);

				if (edge == 0) color = Outline;
				else if (edge == 1) color = Trim;
				else if (edge == 2) color = Highlight;
				else if ((up && fromTop == 0) || (down && y == 0) || (left && x == 0) || (right && fromRight == 0)) color = Seam;

				// Rivets in the corners, kept clear of the trim.
				if (edge > 4 && IsRivet(x) && IsRivet(y)) color = Rivet;

				pixels[y * TileSize + x] = color;
			}
		}

		return CreateSprite(TileSize, TileSize, pixels, TextureWrapMode.Clamp);
	}

	private static bool IsRivet(int value) {
		return value == 5 || value == 6 || value == TileSize - 7 || value == TileSize - 6;
	}

	// ---- Floor and background ----------------------------------------------------------------------------------

	private void CreateFloor(Tilemap walls, BoundsInt bounds) {
		// A 2 x 2 tile pattern with panel seams and corner rivets.
		const int size = TileSize * 2;
		Color32 floor = new Color32(0x16, 0x1d, 0x2e, 255);
		Color32 seam = new Color32(0x0f, 0x14, 0x20, 255);
		Color32 subSeam = new Color32(0x1c, 0x24, 0x38, 255);
		Color32 speck = new Color32(0x20, 0x2a, 0x42, 255);
		Color32 bolt = new Color32(0x2e, 0x3a, 0x57, 255);

		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Color32 color = floor;
				if (Hash(x, y) % 53 == 0) color = speck;
				if (x == TileSize || y == TileSize) color = subSeam;
				if (x == 0 || y == 0) color = seam;
				if ((x == 4 || x == size - 5) && (y == 4 || y == size - 5)) color = bolt;
				pixels[y * size + x] = color;
			}
		}

		Vector3 min = walls.CellToWorld(bounds.min) + Vector3.one;
		Vector3 max = walls.CellToWorld(bounds.max) - Vector3.one;
		CreateTiledSprite("Floor", CreateSprite(size, size, pixels, TextureWrapMode.Repeat), (min + max) / 2f, max - min, -100);
	}

	private void CreateStarfield(Tilemap walls, BoundsInt bounds) {
		const int size = 128;
		Color32 space = new Color32(0x08, 0x0b, 0x16, 255);

		Color32[] pixels = new Color32[size * size];
		for (int i = 0; i < pixels.Length; i++) pixels[i] = space;

		for (int i = 0; i < 70; i++) {
			int x = (int)(Hash(i, 11) % size);
			int y = (int)(Hash(i, 29) % size);
			byte shade = (byte)(90 + Hash(i, 7) % 140);
			pixels[y * size + x] = new Color32(shade, shade, (byte)Mathf.Min(255, shade + 30), 255);

			// A few brighter stars get a small plus shape.
			if (i % 9 == 0) {
				Color32 glow = new Color32(0x3a, 0x4a, 0x7a, 255);
				pixels[y * size + (x + 1) % size] = glow;
				pixels[y * size + (x + size - 1) % size] = glow;
				pixels[((y + 1) % size) * size + x] = glow;
				pixels[((y + size - 1) % size) * size + x] = glow;
			}
		}

		Vector3 min = walls.CellToWorld(bounds.min);
		Vector3 max = walls.CellToWorld(bounds.max);
		Vector3 size3 = max - min + Vector3.one * (StarfieldMargin * 2);
		// Stars are drawn at half the density of the art so they read as distant.
		Sprite sprite = CreateSprite(size, size, pixels, TextureWrapMode.Repeat, PixelsPerUnit / 2f);
		CreateTiledSprite("Starfield", sprite, (min + max) / 2f, size3, -200);
	}

	private void CreateTiledSprite(string objectName, Sprite sprite, Vector3 center, Vector3 size, int sortingOrder) {
		GameObject go = new GameObject(objectName);
		go.transform.SetParent(transform, false);
		go.transform.position = new Vector3(center.x, center.y, 0f);

		SpriteRenderer spriteRenderer = go.AddComponent<SpriteRenderer>();
		spriteRenderer.sprite = sprite;
		spriteRenderer.drawMode = SpriteDrawMode.Tiled;
		spriteRenderer.size = new Vector2(size.x, size.y);
		spriteRenderer.sortingOrder = sortingOrder;
	}

	// ---- Spawn pads --------------------------------------------------------------------------------------------

	private void CreateSpawnPads() {
		GameObject root = GameObject.Find(SpawnRootName);
		if (root == null) return;

		// A 3 x 3 tile landing ring.
		const int size = TileSize * 3;
		Color32 ring = new Color32(0x4f, 0xc3, 0xe6, 255);
		Color32 innerRing = new Color32(0x2a, 0x6a, 0x86, 255);
		Color32 clear = new Color32(0, 0, 0, 0);

		Color32[] pixels = new Color32[size * size];
		float centre = (size - 1) / 2f;
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
				Color32 color = clear;
				if (distance >= 44f && distance < 46f && ((x + y) / 4) % 2 == 0) color = ring;
				else if (distance >= 30f && distance < 31.5f) color = innerRing;
				pixels[y * size + x] = color;
			}
		}

		Sprite sprite = CreateSprite(size, size, pixels, TextureWrapMode.Clamp);
		foreach (Transform spawn in root.transform) {
			GameObject pad = new GameObject(spawn.name + "_Pad");
			pad.transform.SetParent(transform, false);
			pad.transform.position = new Vector3(spawn.position.x, spawn.position.y, 0f);

			SpriteRenderer spriteRenderer = pad.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			spriteRenderer.sortingOrder = -90;
			spawnPads.Add((spawn, pad.transform));
		}
		PlaceSpawnPads();
	}

	// ---- Helpers -----------------------------------------------------------------------------------------------

	private static Sprite CreateSprite(int width, int height, Color32[] pixels, TextureWrapMode wrap, float pixelsPerUnit = PixelsPerUnit) {
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = wrap
		};
		texture.SetPixels32(pixels);
		texture.Apply();

		return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect);
	}

	// A small deterministic hash so the speckle pattern is the same on every run and every machine.
	private static uint Hash(int x, int y) {
		unchecked {
			uint h = (uint)x * 73856093u ^ (uint)y * 19349663u;
			h ^= h >> 13;
			h *= 0x5bd1e995u;
			h ^= h >> 15;
			return h;
		}
	}
}
