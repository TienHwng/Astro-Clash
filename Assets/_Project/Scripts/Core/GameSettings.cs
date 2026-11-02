using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameLanguage {
	English,
	Vietnamese
}

// Player settings saved on this device: music and sound volume, frame-rate cap, vibration, on-screen control
// size and side, and the menu language. Applied when the game starts and again after every scene load,
// so scene scripts cannot override them.
public static class GameSettings {
	public static readonly int[] FrameRateOptions = { 30, 60, 120 };
	public const float MinControlScale = 0.8f;
	public const float MaxControlScale = 1.3f;

	private const string OldVolumeKey = "Settings.Volume"; // the single volume slider of earlier versions
	private const string MasterKey = "Settings.Master";
	private const string MusicKey = "Settings.Music";
	private const string SfxKey = "Settings.Sfx";
	private const string FrameRateKey = "Settings.FrameRate";
	private const string VibrationKey = "Settings.Vibration";
	// ".v3": button size starts again from 100% for everyone. Earlier builds saved the 80% minimum by mistake
	// whenever the Settings window was built (see SettingsPanel.AddSliderRow).
	private const string ControlScaleKey = "Settings.ControlScale.v3";
	private const string LeftHandedKey = "Settings.LeftHanded";
	private const string LanguageKey = "Settings.Language";
	private const string AimAssistKey = "Settings.AimAssist";
	private const float DefaultVolume = 0.8f;
	private const int DefaultFrameRate = 60;

	// Raised after any setting changes, so open screens (audio, on-screen controls) can follow.
	public static event Action Changed;

	// Everything the game plays, on top of the music and sound sliders.
	public static float MasterVolume {
		get => Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, 1f));
		set => SaveFloat(MasterKey, Mathf.Clamp01(value));
	}

	public static float MusicVolume {
		get => Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, PlayerPrefs.GetFloat(OldVolumeKey, DefaultVolume)));
		set => SaveFloat(MusicKey, Mathf.Clamp01(value));
	}

	public static float SfxVolume {
		get => Mathf.Clamp01(PlayerPrefs.GetFloat(SfxKey, PlayerPrefs.GetFloat(OldVolumeKey, DefaultVolume)));
		set => SaveFloat(SfxKey, Mathf.Clamp01(value));
	}

	public static int FrameRate {
		get {
			int saved = PlayerPrefs.GetInt(FrameRateKey, DefaultFrameRate);
			return Array.IndexOf(FrameRateOptions, saved) >= 0 ? saved : DefaultFrameRate;
		}
		set => SaveInt(FrameRateKey, value);
	}

	public static bool Vibration {
		get => PlayerPrefs.GetInt(VibrationKey, 1) == 1;
		set => SaveInt(VibrationKey, value ? 1 : 0);
	}

	// Size of the on-screen joystick and buttons, 1 = normal.
	public static float ControlScale {
		get => Mathf.Clamp(PlayerPrefs.GetFloat(ControlScaleKey, 1f), MinControlScale, MaxControlScale);
		set => SaveFloat(ControlScaleKey, Mathf.Clamp(value, MinControlScale, MaxControlScale));
	}

	// Joystick on the right and the buttons on the left.
	public static bool LeftHanded {
		get => PlayerPrefs.GetInt(LeftHandedKey, 0) == 1;
		set => SaveInt(LeftHandedKey, value ? 1 : 0);
	}

	// Pulls the joystick aim onto an enemy close to the aim line (on-screen controls only).
	public static bool AimAssist {
		get => PlayerPrefs.GetInt(AimAssistKey, 1) == 1;
		set => SaveInt(AimAssistKey, value ? 1 : 0);
	}

	public static GameLanguage Language {
		get => PlayerPrefs.GetInt(LanguageKey, 0) == 1 ? GameLanguage.Vietnamese : GameLanguage.English;
		set => SaveInt(LanguageKey, value == GameLanguage.Vietnamese ? 1 : 0);
	}

	private static void SaveFloat(string key, float value) {
		PlayerPrefs.SetFloat(key, value);
		PlayerPrefs.Save();
		Apply();
	}

	private static void SaveInt(string key, int value) {
		PlayerPrefs.SetInt(key, value);
		PlayerPrefs.Save();
		Apply();
	}

	public static void Apply() {
		// Music and sound are set per source (AudioManager, ScreenFx); the master volume scales them all.
		AudioListener.volume = MasterVolume;

		// vSync would ignore targetFrameRate on desktop; phones always cap at the screen's refresh rate anyway.
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = FrameRate;
		Changed?.Invoke();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Install() {
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneLoaded += OnSceneLoaded;
		Apply();
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		Apply();
	}
}
