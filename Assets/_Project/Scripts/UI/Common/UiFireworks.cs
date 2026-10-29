using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Pixel fireworks bursting over a UI panel (the result screen). Each burst is a handful of small squares
// that fly out, fall a little and fade. Runs while the component is enabled.
public class UiFireworks : MonoBehaviour {
	private const float BurstInterval = 0.45f;
	private const int SparksPerBurst = 16;
	private const float SparkLife = 0.9f;

	private static readonly Color[] Colors = { PixelUI.Yellow, PixelUI.Orange, PixelUI.Cyan, PixelUI.Green, PixelUI.Red, PixelUI.Purple };

	private struct Spark {
		public RectTransform rect;
		public Image image;
		public Vector2 velocity;
		public float age;
	}

	private RectTransform area;
	private readonly List<Spark> sparks = new List<Spark>();
	private readonly Stack<RectTransform> pool = new Stack<RectTransform>();
	private float nextBurstAt;

	private void Awake() {
		area = (RectTransform)transform;
	}

	private void OnDisable() {
		foreach (Spark spark in sparks) Recycle(spark.rect);
		sparks.Clear();
	}

	private void Update() {
		if (Time.unscaledTime >= nextBurstAt) {
			nextBurstAt = Time.unscaledTime + BurstInterval;
			Burst();
		}

		float dt = Time.unscaledDeltaTime;
		for (int i = sparks.Count - 1; i >= 0; i--) {
			Spark spark = sparks[i];
			spark.age += dt;
			if (spark.age >= SparkLife) {
				Recycle(spark.rect);
				sparks.RemoveAt(i);
				continue;
			}
			spark.velocity += Vector2.down * 260f * dt; // a little gravity
			spark.rect.anchoredPosition += spark.velocity * dt;
			Color color = spark.image.color;
			color.a = 1f - spark.age / SparkLife;
			spark.image.color = color;
			sparks[i] = spark;
		}
	}

	private void Burst() {
		Vector2 size = area.rect.size;
		Vector2 centre = new Vector2(Random.Range(-size.x * 0.45f, size.x * 0.45f), Random.Range(size.y * 0.05f, size.y * 0.45f));
		Color color = Colors[Random.Range(0, Colors.Length)];

		for (int i = 0; i < SparksPerBurst; i++) {
			RectTransform rect = pool.Count > 0 ? pool.Pop() : CreateSpark();
			rect.gameObject.SetActive(true);
			rect.SetAsLastSibling();
			rect.anchoredPosition = centre;
			Image image = rect.GetComponent<Image>();
			image.color = Color.Lerp(color, Color.white, Random.value * 0.3f);

			float angle = i / (float)SparksPerBurst * Mathf.PI * 2f + Random.Range(-0.15f, 0.15f);
			float speed = Random.Range(160f, 320f);
			sparks.Add(new Spark { rect = rect, image = image, velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed });
		}
	}

	private RectTransform CreateSpark() {
		RectTransform rect = PixelUI.NewRect(area, "Spark");
		rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.sizeDelta = new Vector2(12f, 12f);
		Image image = rect.gameObject.AddComponent<Image>();
		image.raycastTarget = false;
		return rect;
	}

	private void Recycle(RectTransform rect) {
		if (rect == null) return;
		rect.gameObject.SetActive(false);
		pool.Push(rect);
	}
}
