using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// A tiny 5 x 7 bitmap font for titles, headings and button labels, so the menus match the pixel-art ships.
// Text is drawn once into a texture (with an optional gradient, outline and drop shadow) and cached.
public static class PixelFont {
	public const int GlyphHeight = 7;
	private const int LetterSpacing = 1;
	private const int SpaceWidth = 3;

	public static readonly Color DefaultOutline = new Color32(0x0a, 0x0d, 0x17, 255);
	public static readonly Color DefaultShadow = new Color32(0x05, 0x07, 0x0d, 180);

	private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();
	private static Dictionary<char, bool[,]> glyphs;

	// Draws `text` (upper-cased; unknown characters become "?") and returns a sprite with 1 texture pixel per font pixel.
	// Vietnamese accents are drawn too: each letter is split into its base letter and its marks, and the marks are
	// placed above (or below, for the dot) the letter, so names like "Hưng" or "Quang" both render in pixel style.
	public static Sprite Render(string text, Color top, Color bottom, Color outline, Color shadow) {
		text = text ?? string.Empty;
		string key = $"{text}|{(Color32)top}|{(Color32)bottom}|{(Color32)outline}|{(Color32)shadow}";
		if (cache.TryGetValue(key, out Sprite cached)) return cached;

		if (glyphs == null) BuildGlyphs();

		// Split into letters, each with the accent marks that follow it.
		List<Run> runs = new List<Run>();
		string decomposed = text.Normalize(NormalizationForm.FormD).ToUpperInvariant();
		foreach (char raw in decomposed) {
			if (CharUnicodeInfo.GetUnicodeCategory(raw) == UnicodeCategory.NonSpacingMark) {
				if (runs.Count > 0 && runs[runs.Count - 1].glyph != null) runs[runs.Count - 1].marks.Add(raw);
				continue;
			}
			bool[,] glyph = raw == ' ' ? null : (glyphs.TryGetValue(raw, out bool[,] g) ? g : glyphs['?']);
			runs.Add(new Run { glyph = glyph, marks = new List<char>() });
		}

		// Room above the letters for stacked accents, and below for the dot.
		int above = 0;
		int below = 0;
		int textWidth = 0;
		foreach (Run run in runs) {
			int stacked = 0;
			foreach (char mark in run.marks) {
				if (mark == DotBelow) below = 2;
				else if (mark == Horn) above = Mathf.Max(above, 1); // the horn's tip pokes one row above the letter
				else if (AboveMarks.ContainsKey(mark)) stacked++;
			}
			above = Mathf.Max(above, stacked * 3);
			textWidth += RunWidth(run) + LetterSpacing;
		}
		textWidth = Mathf.Max(1, textWidth - LetterSpacing);

		int width = textWidth + 3;
		int height = GlyphHeight + above + below + 3;
		int glyphTop = 1 + above; // row (from the top) of the first glyph row
		bool[,] ink = new bool[width, height];
		Color[,] inkColor = new Color[width, height];

		void Plot(int x, int rowFromTop, float shade) {
			int y = height - 1 - rowFromTop;
			if (x < 0 || x >= width || y < 0 || y >= height) return;
			ink[x, y] = true;
			inkColor[x, y] = Color.Lerp(top, bottom, Mathf.Clamp01(shade));
		}

		int cursor = 1;
		foreach (Run run in runs) {
			if (run.glyph == null) {
				cursor += SpaceWidth + LetterSpacing;
				continue;
			}
			int glyphWidth = run.glyph.GetLength(0);
			for (int gx = 0; gx < glyphWidth; gx++) {
				for (int gy = 0; gy < GlyphHeight; gy++) {
					if (run.glyph[gx, gy]) Plot(cursor + gx, glyphTop + gy, gy / (float)(GlyphHeight - 1));
				}
			}

			// Accents: stacked upward from just above the letter, centred on it.
			int stack = 0;
			foreach (char mark in run.marks) {
				if (mark == Horn) {
					// A small tick up and to the right of the letter (Ư, Ơ), clear of the letter's own stroke.
					Plot(cursor + glyphWidth + 1, glyphTop, 0f);
					Plot(cursor + glyphWidth + 2, glyphTop - 1, 0f);
					continue;
				}
				if (mark == DotBelow) {
					Plot(cursor + glyphWidth / 2, glyphTop + GlyphHeight + 1, 1f);
					continue;
				}
				if (!AboveMarks.TryGetValue(mark, out string[] pattern)) continue;
				int markWidth = pattern[0].Length;
				int left = cursor + (glyphWidth - markWidth) / 2;
				int markTop = glyphTop - 3 * (stack + 1);
				for (int row = 0; row < pattern.Length; row++) {
					for (int col = 0; col < markWidth; col++) {
						if (pattern[row][col] == '#') Plot(left + col, markTop + row, 0f);
					}
				}
				stack++;
			}
			cursor += RunWidth(run) + LetterSpacing;
		}

		Color32[] pixels = new Color32[width * height];
		for (int y = 0; y < height; y++) {
			for (int x = 0; x < width; x++) {
				Color color = Color.clear;
				if (ink[x, y]) {
					color = inkColor[x, y];
				} else if (outline.a > 0f && TouchesInk(ink, x, y, width, height)) {
					color = outline;
				} else if (shadow.a > 0f && x > 0 && y < height - 1 && IsOutlined(ink, outline, x - 1, y + 1, width, height)) {
					// The drop shadow follows the outlined shape, one pixel down and to the right.
					color = shadow;
				}
				pixels[y * width + x] = color;
			}
		}

		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();

		Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
		cache[key] = sprite;
		return sprite;
	}

	private class Run {
		public bool[,] glyph;
		public List<char> marks;
	}

	private const char Horn = '\u031B';
	private const char DotBelow = '\u0323';

	// Accent shapes drawn above a letter (rows top to bottom).
	private static readonly Dictionary<char, string[]> AboveMarks = new Dictionary<char, string[]> {
		{ '\u0300', new[] { "#.", ".#" } },        // grave (huyền)
		{ '\u0301', new[] { ".#", "#." } },        // acute (sắc)
		{ '\u0303', new[] { ".#.#", "#.#." } },    // tilde (ngã)
		{ '\u0309', new[] { "##", ".#" } },        // hook above (hỏi)
		{ '\u0302', new[] { ".#.", "#.#" } },      // circumflex (mũ)
		{ '\u0306', new[] { "#.#", ".#." } },      // breve (trăng)
		{ '\u0308', new[] { "#.#", "..." } },      // diaeresis, for other languages
	};

	private static int RunWidth(Run run) {
		if (run.glyph == null) return SpaceWidth;
		return run.glyph.GetLength(0) + (run.marks.Contains(Horn) ? 2 : 0);
	}

	// Render leaves room above the letters for stacked accents and below them for the dot, so in a centred
	// label the letters of "HƯỚNG DẪN" sit lower than those of "CÀI ĐẶT". This is how far (in font pixels)
	// the letters are below the middle of the sprite, compared with text without accents; move a centred
	// label up by it and words with and without accents line up.
	public static float AccentShift(string text) {
		MarkRows(text, out int above, out int below);
		return (above - below) / 2f;
	}

	// How many font-pixel rows Render adds above the letters for accents and below them for the dot.
	// Rendered sprites are, from the top: 1 outline row, `above`, the 7 letter rows, `below`, outline and shadow.
	public static void MarkRows(string text, out int above, out int below) {
		above = 0;
		below = 0;
		int stacked = 0;
		bool letter = false;
		foreach (char raw in (text ?? string.Empty).Normalize(NormalizationForm.FormD).ToUpperInvariant()) {
			if (CharUnicodeInfo.GetUnicodeCategory(raw) != UnicodeCategory.NonSpacingMark) {
				letter = raw != ' ';
				stacked = 0;
				continue;
			}
			if (!letter) continue; // Render drops marks that follow a space
			if (raw == DotBelow) below = 2;
			else if (raw == Horn) above = Mathf.Max(above, 1);
			else if (AboveMarks.ContainsKey(raw)) above = Mathf.Max(above, ++stacked * 3);
		}
	}

	public static Sprite Render(string text, Color color) {
		return Render(text, color, color, DefaultOutline, DefaultShadow);
	}

	private static bool IsOutlined(bool[,] ink, Color outline, int x, int y, int width, int height) {
		return ink[x, y] || (outline.a > 0f && TouchesInk(ink, x, y, width, height));
	}

	private static bool TouchesInk(bool[,] ink, int x, int y, int width, int height) {
		for (int dx = -1; dx <= 1; dx++) {
			for (int dy = -1; dy <= 1; dy++) {
				int nx = x + dx;
				int ny = y + dy;
				if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
				if (ink[nx, ny]) return true;
			}
		}
		return false;
	}

	private static void Add(char symbol, params string[] rows) {
		// Trim empty columns on both sides so narrow characters (I, 1, ".") take less room.
		int first = 5;
		int last = -1;
		for (int x = 0; x < 5; x++) {
			foreach (string row in rows) {
				if (x < row.Length && row[x] == '#') {
					first = Mathf.Min(first, x);
					last = Mathf.Max(last, x);
				}
			}
		}
		if (last < first) {
			first = 0;
			last = 0;
		}

		bool[,] glyph = new bool[last - first + 1, GlyphHeight];
		for (int y = 0; y < GlyphHeight && y < rows.Length; y++) {
			for (int x = first; x <= last; x++) {
				glyph[x - first, y] = x < rows[y].Length && rows[y][x] == '#';
			}
		}
		glyphs[symbol] = glyph;
	}

	private static void BuildGlyphs() {
		glyphs = new Dictionary<char, bool[,]>();

		Add('A', ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#");
		Add('B', "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####.");
		Add('C', ".###.", "#...#", "#....", "#....", "#....", "#...#", ".###.");
		Add('D', "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####.");
		Add('E', "#####", "#....", "#....", "####.", "#....", "#....", "#####");
		Add('F', "#####", "#....", "#....", "####.", "#....", "#....", "#....");
		Add('G', ".###.", "#...#", "#....", "#.###", "#...#", "#...#", ".###.");
		Add('H', "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#");
		Add('I', "###..", ".#...", ".#...", ".#...", ".#...", ".#...", "###..");
		Add('J', "..###", "...#.", "...#.", "...#.", "#..#.", "#..#.", ".##..");
		Add('K', "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#");
		Add('L', "#....", "#....", "#....", "#....", "#....", "#....", "#####");
		Add('M', "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#");
		Add('N', "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#");
		Add('O', ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.");
		Add('P', "####.", "#...#", "#...#", "####.", "#....", "#....", "#....");
		Add('Q', ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#");
		Add('R', "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#");
		Add('S', ".####", "#....", "#....", ".###.", "....#", "....#", "####.");
		Add('T', "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#..");
		Add('U', "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.");
		Add('V', "#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#..");
		Add('W', "#...#", "#...#", "#...#", "#.#.#", "#.#.#", "#.#.#", ".#.#.");
		Add('X', "#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#");
		Add('Y', "#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#..");
		Add('Z', "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####");

		Add('0', ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###.");
		Add('1', ".#...", "##...", ".#...", ".#...", ".#...", ".#...", "###..");
		Add('2', ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####");
		Add('3', "####.", "....#", "....#", ".###.", "....#", "....#", "####.");
		Add('4', "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#.");
		Add('5', "#####", "#....", "####.", "....#", "....#", "#...#", ".###.");
		Add('6', ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###.");
		Add('7', "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#...");
		Add('8', ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###.");
		Add('9', ".###.", "#...#", "#...#", ".####", "....#", "....#", ".###.");

		Add('-', ".....", ".....", ".....", "####.", ".....", ".....", ".....");
		Add(':', ".....", "#....", ".....", ".....", ".....", "#....", ".....");
		Add('.', ".....", ".....", ".....", ".....", ".....", ".....", "#....");
		Add(',', ".....", ".....", ".....", ".....", ".....", "#....", "#....");
		Add('!', "#....", "#....", "#....", "#....", "#....", ".....", "#....");
		Add('?', ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#..");
		Add('/', "....#", "....#", "...#.", "..#..", ".#...", "#....", "#....");
		Add('%', "##..#", "##..#", "...#.", "..#..", ".#...", "#..##", "#..##");
		Add('+', ".....", "..#..", "..#..", "#####", "..#..", "..#..", ".....");
		Add('\'', "#....", "#....", ".....", ".....", ".....", ".....", ".....");
		Add('(', "..#..", ".#...", "#....", "#....", "#....", ".#...", "..#..");
		Add(')', "#....", ".#...", "..#..", "..#..", "..#..", ".#...", "#....");
		Add('\u0110', "####.", ".#..#", ".#..#", "###.#", ".#..#", ".#..#", "####."); // Đ
		Add('\u00B7', ".....", ".....", ".....", "#....", ".....", ".....", "....."); // ·
		Add('\u00BB', ".....", "#.#..", ".#.#.", "..#.#", ".#.#.", "#.#..", "....."); // »
		Add('<', "...#.", "..#..", ".#...", "#....", ".#...", "..#..", "...#.");
		Add('>', "#....", ".#...", "..#..", "...#.", "..#..", ".#...", "#....");
	}
}
