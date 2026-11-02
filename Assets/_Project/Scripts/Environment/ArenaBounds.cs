using UnityEngine;
using UnityEngine.Tilemaps;

// Shrinks the playable area when only a few pilots are in the match, so fights happen quickly.
// Four solid energy fences close in around the centre of the map; every machine builds the same fences
// (the host decides the size and sends it in the match state), so ships and bullets collide the same everywhere.
public class ArenaBounds : MonoBehaviour {
	private const float FenceThickness = 1f;

	public static ArenaBounds Instance { get; private set; }

	// The area ships can fly in right now (the whole map when the fences are open).
	public static Rect Current => Instance != null && Instance.ready ? Instance.current : new Rect(-1000f, -1000f, 2000f, 2000f);
	public static float CurrentScale => Instance != null ? Instance.scale : 1f;

	private Rect full;
	private Rect current;
	private float scale = 1f;
	private bool ready;
	private readonly GameObject[] fences = new GameObject[4];
	private static Sprite fenceSprite;

	// 1-2 pilots play in 60% of the map, 3 in 80%, 4 or more in all of it.
	public static float ScaleFor(int pilots) {
		return pilots <= 2 ? 0.6f : pilots == 3 ? 0.8f : 1f;
	}

	// Where a ship really appears for a spawn point. Inside the current area that is the point itself. When
	// the fences have closed in, the point is pulled toward the centre by the same amount the area shrank
	// (so the spawns keep their spread), then nudged off any wall. Every machine computes the same answer
	// from the same map and fences, so the landing pads (MapDecorator) are drawn exactly where ships appear.
	public const float SpawnMargin = 3f;
	private const float SpawnClearRadius = 1.2f;

	public static Vector2 SpawnPositionFor(Vector2 point) {
		Rect area = Current;
		bool inside = point.x >= area.xMin + SpawnMargin && point.x <= area.xMax - SpawnMargin
			&& point.y >= area.yMin + SpawnMargin && point.y <= area.yMax - SpawnMargin;
		if (inside) return point;

		Vector2 pulled = ClampInside(area.center + (point - area.center) * CurrentScale, SpawnMargin);
		if (IsClear(pulled)) return pulled;

		// Look for open floor nearby, closest rings first, in a fixed order so all machines agree.
		for (float distance = 1f; distance <= 6f; distance += 1f) {
			for (int step = 0; step < 8; step++) {
				float angle = step * Mathf.PI / 4f;
				Vector2 candidate = ClampInside(pulled + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance, SpawnMargin);
				if (IsClear(candidate)) return candidate;
			}
		}
		return pulled;
	}

	// Nothing solid and still (walls, pillars, fences) at this spot. Ships, bullets and pickups do not count.
	private static bool IsClear(Vector2 position) {
		foreach (Collider2D hit in Physics2D.OverlapCircleAll(position, SpawnClearRadius)) {
			if (hit.isTrigger) continue;
			Rigidbody2D body = hit.attachedRigidbody;
			if (body != null && body.bodyType != RigidbodyType2D.Static) continue;
			return false;
		}
		return true;
	}

	public static Vector2 ClampInside(Vector2 position, float margin) {
		Rect area = Current;
		return new Vector2(
			Mathf.Clamp(position.x, area.xMin + margin, area.xMax - margin),
			Mathf.Clamp(position.y, area.yMin + margin, area.yMax - margin));
	}

	private void Awake() {
		Instance = this;

		Tilemap walls = null;
		foreach (Tilemap tilemap in FindObjectsByType<Tilemap>(FindObjectsSortMode.None)) {
			if (tilemap.name == "Wall") {
				walls = tilemap;
				break;
			}
		}
		if (walls == null || !MapDecorator.TryGetWallBounds(walls, out BoundsInt bounds)) return;

		// The floor inside the outer wall.
		Vector2 min = walls.CellToWorld(bounds.min) + Vector3.one;
		Vector2 max = walls.CellToWorld(bounds.max) - Vector3.one;
		full = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
		current = full;
		ready = true;

		for (int i = 0; i < fences.Length; i++) fences[i] = CreateFence(i);
	}

	private void OnDestroy() {
		if (Instance == this) Instance = null;
	}

	// Host: called before ships spawn and whenever more pilots join. Clients: called from the match state.
	public void SetScale(float newScale) {
		if (!ready) return;
		newScale = Mathf.Clamp(newScale, 0.3f, 1f);
		if (Mathf.Approximately(newScale, scale)) return;

		scale = newScale;
		Vector2 size = full.size * scale;
		current = new Rect(full.center - size / 2f, size);

		bool open = scale >= 0.999f;
		for (int i = 0; i < fences.Length; i++) {
			fences[i].SetActive(!open);
			if (!open) PlaceFence(i);
		}
		Physics2D.SyncTransforms(); // so the spawn check below sees the fences where they are now
		MapDecorator.PlaceSpawnPads();
	}

	private GameObject CreateFence(int index) {
		GameObject go = new GameObject($"ArenaFence{index}");
		go.transform.SetParent(transform, false);
		go.AddComponent<BoxCollider2D>();
		SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
		renderer.sprite = FenceSprite();
		renderer.drawMode = SpriteDrawMode.Tiled;
		renderer.sortingOrder = -20;
		go.SetActive(false);
		return go;
	}

	// 0 = top, 1 = bottom, 2 = left, 3 = right; each fence sits just outside the current area.
	private void PlaceFence(int index) {
		float t = FenceThickness;
		Vector2 centre;
		Vector2 size;
		switch (index) {
			case 0:
				centre = new Vector2(current.center.x, current.yMax + t / 2f);
				size = new Vector2(current.width + 2f * t, t);
				break;
			case 1:
				centre = new Vector2(current.center.x, current.yMin - t / 2f);
				size = new Vector2(current.width + 2f * t, t);
				break;
			case 2:
				centre = new Vector2(current.xMin - t / 2f, current.center.y);
				size = new Vector2(t, current.height);
				break;
			default:
				centre = new Vector2(current.xMax + t / 2f, current.center.y);
				size = new Vector2(t, current.height);
				break;
		}

		GameObject fence = fences[index];
		fence.transform.position = new Vector3(centre.x, centre.y, 0f);
		fence.GetComponent<BoxCollider2D>().size = size;
		fence.GetComponent<SpriteRenderer>().size = size;
	}

	// Diagonal orange and dark stripes, the usual "do not cross" look, tiled along the fence.
	private static Sprite FenceSprite() {
		if (fenceSprite != null) return fenceSprite;

		const int size = 16;
		Color32 stripe = new Color32(0xff, 0x9a, 0x2e, 230);
		Color32 dark = new Color32(0x2a, 0x1a, 0x10, 230);
		Color32 edge = new Color32(0xff, 0xd1, 0x66, 255);
		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				Color32 color = ((x + y) / 4) % 2 == 0 ? stripe : dark;
				if (y == 0 || y == size - 1) color = edge;
				pixels[y * size + x] = color;
			}
		}

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Repeat
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		fenceSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size, 0, SpriteMeshType.FullRect);
		return fenceSprite;
	}
}
