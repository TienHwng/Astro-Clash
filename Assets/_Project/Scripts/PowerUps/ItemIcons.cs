using System.Collections.Generic;
using UnityEngine;

// Pixel-art icons for the pickups on the map and the POWER button, drawn from small text maps so they need no image files.
public static class ItemIcons {
	private const int Size = 16;
	private const float PixelsPerUnit = 20f;

	private static readonly Dictionary<PowerUpType, Sprite> cache = new Dictionary<PowerUpType, Sprite>();

	// D outline, W white, G grey, R red, O orange, Y yellow, C cyan, g green, P purple, K black. A dot is transparent.
	private static readonly string[] Missile = {
		".......DD.......",
		"......DRRD......",
		"......DRRD......",
		".....DRRRRD.....",
		".....DWRRRD.....",
		".....DWRRRD.....",
		".....DGGGGD.....",
		".....DGWGGD.....",
		".....DGWGGD.....",
		".....DGGGGD.....",
		"....DDGGGGDD....",
		"...DRRDGGDRRD...",
		"...DRRD..DRRD...",
		".....DOOOOD.....",
		"......DYYD......",
		".......DD.......",
	};

	private static readonly string[] Laser = {
		"................",
		".......DD.......",
		"......DCCD......",
		"......DWWD......",
		".....DCWWCD.....",
		"......DWWD......",
		"......DCCD......",
		".....DCWWCD.....",
		"......DWWD......",
		"......DCCD......",
		".....DCWWCD.....",
		"......DWWD......",
		"....DDDDDDDD....",
		"...DGGGGGGGGD...",
		"...DGRGGGGRGD...",
		"...DDDDDDDDDD...",
	};

	private static readonly string[] Mine = {
		"................",
		".....D.DD.D.....",
		"......DDDD......",
		"...D.DGGGGD.D...",
		"....DGGGGGGD....",
		"..DDGGWWGGGGDD..",
		"...DGGWGGGGGD...",
		".DDGGGGGGRRGGDD.",
		"...DGGGGGRRGGD..",
		"..DDGGGGGGGGDD..",
		"....DGGGGGGD....",
		"...D.DGGGGD.D...",
		"......DDDD......",
		".....D.DD.D.....",
		"................",
		"................",
	};

	private static readonly string[] Clone = {
		"................",
		"................",
		"....D......D....",
		"...DCD....DCD...",
		"...DCD....DCD...",
		"..DCCCD..DCCCD..",
		"..DCWCD..DCWCD..",
		".DCCCCCDDCCCCCD.",
		".DCDCCCDDCCCDCD.",
		".DD.DCD..DCD.DD.",
		".....D....D.....",
		"................",
		"................",
		"................",
		"................",
		"................",
	};

	private static readonly string[] Repair = {
		"................",
		"..DDDDDDDDDDDD..",
		".DWWWWWWWWWWWWD.",
		".DWWWWggggWWWWD.",
		".DWWWWggggWWWWD.",
		".DWWWWggggWWWWD.",
		".DggggggggggggD.",
		".DggggggggggggD.",
		".DggggggggggggD.",
		".DggggggggggggD.",
		".DWWWWggggWWWWD.",
		".DWWWWggggWWWWD.",
		".DWWWWggggWWWWD.",
		".DWWWWWWWWWWWWD.",
		"..DDDDDDDDDDDD..",
		"................",
	};

	private static readonly string[] Shield = {
		"................",
		"...DDDDDDDDDD...",
		"..DCCCCCCCCCCD..",
		"..DCWWCCCCCCCD..",
		"..DCWCCCCCCCCD..",
		"..DCCCCCCCCCCD..",
		"..DCCCCCCCCCCD..",
		"..DCCCCCCCCCCD..",
		"...DCCCCCCCCD...",
		"...DCCCCCCCCD...",
		"....DCCCCCCD....",
		".....DCCCCD.....",
		"......DCCD......",
		".......DD.......",
		"................",
		"................",
	};

	private static readonly string[] Shockwave = {
		"................",
		"....CCCCCCCC....",
		"..CC........CC..",
		".C...CCCCCC...C.",
		".C..C......C..C.",
		"C..C..CCCC..C..C",
		"C..C.C....C.C..C",
		"C..C.C.WW.C.C..C",
		"C..C.C.WW.C.C..C",
		"C..C.C....C.C..C",
		"C..C..CCCC..C..C",
		".C..C......C..C.",
		".C...CCCCCC...C.",
		"..CC........CC..",
		"....CCCCCCCC....",
		"................",
	};

	private static readonly string[] SpreadShot = {
		"..DD...DD...DD..",
		".DYYD.DYYD.DYYD.",
		".DYYD.DYYD.DYYD.",
		"..DD...DD...DD..",
		"...O....O....O..",
		"....O...O...O...",
		".....O..O..O....",
		"......O.O.O.....",
		".......OOO......",
		"......DGGGD.....",
		".....DGWGGGD....",
		".....DGWGGGD....",
		".....DGGGGGD....",
		"....DRRDGDRRD...",
		"....DRRD.DRRD...",
		"......DDDDD.....",
	};

	private static readonly string[] BlackHole = {
		"................",
		".....PPPPPP.....",
		"...PP......PP...",
		"..P...PPPP...P..",
		".P..PP....P...P.",
		".P.P...KK..P..P.",
		"P..P..KKKK.P..P.",
		"P.P..KKKKKK.P.P.",
		"P.P..KKKKKK.P.P.",
		"P..P..KKKK..P..P",
		".P..P..KK..P..P.",
		".P...P....PP..P.",
		"..P...PPPP...P..",
		"...PP......PP...",
		".....PPPPPP.....",
		"................",
	};

	// The sprite for an item, or null when the type has no icon (None and the unused types).
	public static Sprite Get(PowerUpType type) {
		if (cache.TryGetValue(type, out Sprite cached)) return cached;

		string[] rows = type switch {
			PowerUpType.Missile => Missile,
			PowerUpType.Repair => Repair,
			PowerUpType.Shield => Shield,
			PowerUpType.Lazer => Laser,
			PowerUpType.Mine => Mine,
			PowerUpType.Clone => Clone,
			PowerUpType.Shockwave => Shockwave,
			PowerUpType.SpreadShot => SpreadShot,
			PowerUpType.BlackHole => BlackHole,
			_ => null
		};
		if (rows == null) return null;

		Sprite sprite = Build(rows);
		cache[type] = sprite;
		return sprite;
	}

	private static Sprite Build(string[] rows) {
		Color32[] pixels = new Color32[Size * Size];
		for (int row = 0; row < Size; row++) {
			string line = row < rows.Length ? rows[row] : string.Empty;
			for (int x = 0; x < Size; x++) {
				char symbol = x < line.Length ? line[x] : '.';
				pixels[(Size - 1 - row) * Size + x] = ColorOf(symbol);
			}
		}

		Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect);
	}

	private static Color32 ColorOf(char symbol) {
		switch (symbol) {
			case 'D': return new Color32(0x14, 0x18, 0x28, 255);
			case 'W': return new Color32(0xf2, 0xf4, 0xff, 255);
			case 'G': return new Color32(0x9a, 0xa6, 0xc0, 255);
			case 'R': return new Color32(0xd9, 0x3b, 0x3b, 255);
			case 'O': return new Color32(0xff, 0x9a, 0x2e, 255);
			case 'Y': return new Color32(0xff, 0xe0, 0x60, 255);
			case 'C': return new Color32(0x4f, 0xc3, 0xe6, 255);
			case 'g': return new Color32(0x3f, 0xd0, 0x6a, 255);
			case 'P': return new Color32(0x9b, 0x6b, 0xff, 255);
			case 'K': return new Color32(0x05, 0x03, 0x0c, 255);
			default: return new Color32(0, 0, 0, 0);
		}
	}
}
