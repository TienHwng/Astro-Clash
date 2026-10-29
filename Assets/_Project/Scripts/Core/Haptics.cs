using UnityEngine;

// Short vibrations for hits, kills and dashes. iPhone uses the Taptic Engine through a tiny native plugin
// (Assets/Plugins/iOS/AstroHaptics.mm); Android uses the vibrator service. Does nothing on desktop, and
// nothing when Vibration is turned off in Settings.
public static class Haptics {
	public enum Strength {
		Light,
		Medium,
		Heavy
	}

	// Several events in one moment (a hit and a kill) should feel like one buzz, not a rattle.
	private const float MinGapSeconds = 0.06f;
	private static float lastPlayedAt = -1f;

#if UNITY_IOS && !UNITY_EDITOR
	[System.Runtime.InteropServices.DllImport("__Internal")]
	private static extern void _AstroHaptic(int strength);
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
	private static AndroidJavaObject vibrator;
	private static int sdkLevel;
	private static bool androidReady;
#endif

	public static void Play(Strength strength) {
		if (!GameSettings.Vibration) return;
		if (Time.unscaledTime - lastPlayedAt < MinGapSeconds) return;
		lastPlayedAt = Time.unscaledTime;

#if UNITY_IOS && !UNITY_EDITOR
		_AstroHaptic((int)strength);
#elif UNITY_ANDROID && !UNITY_EDITOR
		PlayAndroid(strength);
#endif
	}

#if UNITY_ANDROID && !UNITY_EDITOR
	private static void PlayAndroid(Strength strength) {
		long milliseconds = strength == Strength.Light ? 15 : strength == Strength.Medium ? 30 : 60;
		int amplitude = strength == Strength.Light ? 70 : strength == Strength.Medium ? 150 : 255;
		try {
			if (!androidReady) {
				androidReady = true;
				using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity")) {
					vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
				}
				using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION")) {
					sdkLevel = version.GetStatic<int>("SDK_INT");
				}
			}
			if (vibrator == null) return;

			if (sdkLevel >= 26) {
				using (AndroidJavaClass effects = new AndroidJavaClass("android.os.VibrationEffect"))
				using (AndroidJavaObject effect = effects.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude)) {
					vibrator.Call("vibrate", effect);
				}
			} else {
				vibrator.Call("vibrate", milliseconds);
			}
		} catch (System.Exception) {
			// Unity's own (longer) vibration; referencing it also makes Unity add the VIBRATE permission.
			Handheld.Vibrate();
		}
	}
#endif
}
