using UnityEngine;

// The playable maps, the one this player picked, and a small pixel preview of each layout.
// To add a map: add its scene to Build Settings and an entry below (the preview is one character per 2 x 2 wall tiles).
public static class MapCatalog {
	public class MapInfo {
		public string sceneName;
		public string displayName;
		public string description;
		public Color accent;
		public string[] preview;
	}

	private const string SelectedKey = "Lobby.SelectedMap";

	public static readonly MapInfo[] Maps = {
		new MapInfo {
			sceneName = "GameScene_Quang",
			displayName = "Open Arena",
			description = "A wide open arena with a few small pillars. Pure dogfighting with lots of room to dash.",
			accent = new Color32(0x4f, 0xc3, 0xe6, 255),
			preview = new[] {
				"###########################################",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.............#.......#.....#.............#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.............#.............#.............#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.............#......#......#.............#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"#.........................................#",
				"###########################################",
			}
		},
		new MapInfo {
			sceneName = "GameScene_AstroStation",
			displayName = "Astro Station",
			description = "Long walls split side rooms from a central chamber. Use the corridors and cover to ambush.",
			accent = new Color32(0xff, 0x9a, 0x2e, 255),
			preview = new[] {
				"###########################################",
				"#............##.............##............#",
				"#............##.............##............#",
				"#............##.............##............#",
				"#............##.............##............#",
				"#...#####....##.............##....#####...#",
				"#............##..#########..##............#",
				"#................#########................#",
				"#.........................................#",
				"#.........................................#",
				"#.................#######.................#",
				"#.................#######.................#",
				"#.................#######.................#",
				"#.........................................#",
				"#.........................................#",
				"#................#########................#",
				"#............##..#########..##............#",
				"#...#####....##.............##....#####...#",
				"#............##.............##............#",
				"#............##.............##............#",
				"#............##.............##............#",
				"#............##.............##............#",
				"###########################################",
			}
		},
	};

	public static int SelectedIndex {
		get => Mathf.Clamp(PlayerPrefs.GetInt(SelectedKey, 0), 0, Maps.Length - 1);
		set {
			PlayerPrefs.SetInt(SelectedKey, Mathf.Clamp(value, 0, Maps.Length - 1));
			PlayerPrefs.Save();
		}
	}

	public static MapInfo Selected => Maps[SelectedIndex];

	public static MapInfo FindByScene(string sceneName) {
		foreach (MapInfo map in Maps) {
			if (map.sceneName == sceneName) return map;
		}
		return null;
	}

	public static int IndexOf(MapInfo map) {
		return System.Array.IndexOf(Maps, map);
	}

	// One texture pixel per preview character: walls in the map's accent colour on dark floor.
	public static Sprite CreatePreview(MapInfo map) {
		int height = map.preview.Length;
		int width = map.preview[0].Length;
		Color32 floor = new Color32(0x10, 0x16, 0x28, 255);
		Color32 wall = map.accent;

		Color32[] pixels = new Color32[width * height];
		for (int row = 0; row < height; row++) {
			string line = map.preview[row];
			for (int x = 0; x < width; x++) {
				bool isWall = x < line.Length && line[x] == '#';
				pixels[(height - 1 - row) * width + x] = isWall ? wall : floor;
			}
		}

		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
	}
}
