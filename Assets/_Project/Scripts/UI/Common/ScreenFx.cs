using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Things that live above every scene: the black fade between scenes and the little UI click sound.
// Created once when the game starts and kept across scene loads.
public class ScreenFx : MonoBehaviour {
	private const float FadeSeconds = 0.3f;

	private static ScreenFx instance;

	private Image fade;
	private float fadeTarget;
	private Action afterFadeOut;
	private AudioSource uiAudio;
	private AudioClip clickClip;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Install() {
		if (instance != null) return;
		GameObject go = new GameObject("ScreenFx");
		DontDestroyOnLoad(go);
		instance = go.AddComponent<ScreenFx>();
	}

	// Fades to black, runs `then` (usually a scene load); the next scene fades back in by itself.
	public static void FadeOutThen(Action then) {
		if (instance == null) {
			then?.Invoke();
			return;
		}
		instance.afterFadeOut = then;
		instance.fadeTarget = 1f;
		instance.fade.raycastTarget = true;
	}

	public static void Click() {
		if (instance != null && instance.uiAudio != null) instance.uiAudio.PlayOneShot(instance.clickClip, 0.5f * GameSettings.SfxVolume);
	}

	private void Awake() {
		GameObject canvasGo = new GameObject("FadeCanvas");
		canvasGo.transform.SetParent(transform, false);
		Canvas canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 1000;

		fade = PixelUI.Fill(canvasGo.transform, "Fade", Color.black);
		fade.raycastTarget = false;
		SetAlpha(0f);

		uiAudio = gameObject.AddComponent<AudioSource>();
		uiAudio.playOnAwake = false;
		uiAudio.spatialBlend = 0f;
		clickClip = CreateBlip();

		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDestroy() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	// Every new scene starts black and fades in, so scene changes never pop.
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		SetAlpha(1f);
		fadeTarget = 0f;
		fade.raycastTarget = false;
	}

	private void Update() {
		float alpha = Mathf.MoveTowards(fade.color.a, fadeTarget, Time.unscaledDeltaTime / FadeSeconds);
		SetAlpha(alpha);

		if (fadeTarget >= 1f && alpha >= 1f && afterFadeOut != null) {
			Action then = afterFadeOut;
			afterFadeOut = null;
			then();
		}
	}

	private void SetAlpha(float alpha) {
		Color color = fade.color;
		color.a = alpha;
		fade.color = color;
		fade.enabled = alpha > 0.001f;
	}

	// A short rising square-wave blip, the classic pixel-game menu click, made in code (no audio file needed).
	private static AudioClip CreateBlip() {
		const int rate = 44100;
		const float seconds = 0.06f;
		int samples = Mathf.CeilToInt(rate * seconds);
		float[] data = new float[samples];
		float phase = 0f;
		for (int i = 0; i < samples; i++) {
			float t = i / (float)samples;
			float frequency = Mathf.Lerp(880f, 1320f, t);
			phase += frequency / rate;
			float square = Mathf.Repeat(phase, 1f) < 0.5f ? 1f : -1f;
			data[i] = square * 0.25f * (1f - t);
		}
		AudioClip clip = AudioClip.Create("UiClick", samples, 1, rate, false);
		clip.SetData(data, 0);
		return clip;
	}
}
