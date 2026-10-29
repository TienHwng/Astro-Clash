using UnityEngine;

// A thin dashed pixel circle, drawn once, used for the ArcDash orbit preview.
public static class OrbitRingSprite {
	private const int Size = 128;
	private const float PixelsPerUnit = 32f;
	public const float WorldDiameter = Size / PixelsPerUnit;

	private static Sprite sprite;

	public static Sprite Get() {
		if (sprite != null) return sprite;

		Color32[] pixels = new Color32[Size * Size];
		float centre = (Size - 1) / 2f;
		float outer = Size / 2f - 1f;
		for (int y = 0; y < Size; y++) {
			for (int x = 0; x < Size; x++) {
				float dx = x - centre;
				float dy = y - centre;
				float distance = Mathf.Sqrt(dx * dx + dy * dy);
				bool onRing = distance <= outer && distance > outer - 2f;
				// Dashes: 16 segments around the circle.
				float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg + 180f;
				bool dash = Mathf.Repeat(angle, 22.5f) < 13f;
				pixels[y * Size + x] = onRing && dash ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
			}
		}

		Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), PixelsPerUnit);
		return sprite;
	}
}
