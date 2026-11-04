using UnityEngine;

// The small astronaut shown when a ship is destroyed in Classic mode. Drawn once from a text map.
public static class PilotSprite {
	private static Sprite sprite;

	private static readonly string[] Rows = {
		"....DDDD....",
		"...DWWWWD...",
		"..DWCCCCWD..",
		"..DWCCWCWD..",
		"..DWCCCCWD..",
		"...DWWWWD...",
		"..DDWWWWDD..",
		".DWWWOOWWWD.",
		".DWDWWWWDWD.",
		".DD.DWWD.DD.",
		"....DWWD....",
		"...DWD.DWD..",
		"...DD...DD..",
	};

	public static Sprite Get() {
		if (sprite != null) return sprite;

		int width = Rows[0].Length;
		int height = Rows.Length;
		Color32[] pixels = new Color32[width * height];
		for (int row = 0; row < height; row++) {
			for (int x = 0; x < width; x++) {
				char c = Rows[row][x];
				Color32 color = c switch {
					'D' => new Color32(0x14, 0x18, 0x28, 255),
					'W' => new Color32(0xf2, 0xf4, 0xff, 255),
					'C' => new Color32(0x4f, 0xc3, 0xe6, 255),
					'O' => new Color32(0xff, 0x9a, 0x2e, 255),
					_ => new Color32(0, 0, 0, 0)
				};
				pixels[(height - 1 - row) * width + x] = color;
			}
		}

		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		// 20 pixels per unit: a bit over half the size of a ship.
		sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 20f, 0, SpriteMeshType.FullRect);
		return sprite;
	}
}
