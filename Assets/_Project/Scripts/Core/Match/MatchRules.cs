using System.Collections.Generic;
using UnityEngine;

public enum MatchMode : byte {
	// 120-second match, 3 health, respawn after 3 seconds, most kills wins.
	Deathmatch,
	// The design document's rules: 1 hull, a destroyed ship ejects its pilot, only pilot kills score,
	// last pilot standing ends the round, first to 5 points wins the match.
	Rounds
}

// Which mode the host plays, and the Rounds score that has to survive loading the next round's map.
// Everything here is decided on the host; clients learn the mode from the match state message.
public static class MatchRules {
	public const int TargetScore = 5;
	public const float PilotRecoverySeconds = 4f;
	public const float RoundEndGraceSeconds = 1f;
	public const int RoundsHull = 1;

	private const string SavedModeKey = "Match.Mode";
	private const string SavedTimeKey = "Match.DeathmatchSeconds";

	// Deathmatch length choices, in seconds.
	public static readonly int[] DeathmatchTimes = { 30, 60, 90, 120 };

	// Deathmatch length for the next match. Set by the lobby or the LAN window before hosting.
	public static int DeathmatchSeconds { get; set; } = 120;

	// The Deathmatch length last chosen on this device.
	public static int SavedDeathmatchSeconds {
		get => ClampTime(PlayerPrefs.GetInt(SavedTimeKey, 120));
		set {
			PlayerPrefs.SetInt(SavedTimeKey, ClampTime(value));
			PlayerPrefs.Save();
		}
	}

	public static int ClampTime(int seconds) {
		return System.Array.IndexOf(DeathmatchTimes, seconds) >= 0 ? seconds : 120;
	}

	public static int NextTime(int seconds) {
		int index = System.Array.IndexOf(DeathmatchTimes, seconds);
		return DeathmatchTimes[(index + 1) % DeathmatchTimes.Length];
	}

	public static MatchMode Mode { get; set; } = MatchMode.Deathmatch;

	// Rounds mode, host only: points per player and the current round, kept across scene loads.
	public static readonly Dictionary<ulong, int> Scores = new Dictionary<ulong, int>();
	public static int RoundNumber { get; set; }

	// Rounds mode: names from earlier rounds, so the scoreboard can list players who are sitting a round out.
	public static readonly Dictionary<ulong, string> Names = new Dictionary<ulong, string>();

	// Rounds mode sudden death: when several players tie at the target score, only they play the next round.
	public static readonly HashSet<ulong> SuddenDeathPlayers = new HashSet<ulong>();
	public static bool SuddenDeath => SuddenDeathPlayers.Count > 0;
	public static bool IsSittingOut(ulong playerId) => SuddenDeath && !SuddenDeathPlayers.Contains(playerId);

	// Set right before the next round's map loads, so the new scene continues the match instead of starting over.
	public static bool ContinueRounds { get; set; }

	// The mode last picked in a LAN window, remembered on this device.
	public static MatchMode SavedMode {
		get => PlayerPrefs.GetInt(SavedModeKey, 0) == 1 ? MatchMode.Rounds : MatchMode.Deathmatch;
		set {
			PlayerPrefs.SetInt(SavedModeKey, value == MatchMode.Rounds ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	// Call before hosting a new match.
	public static void BeginSession(MatchMode mode) {
		Mode = mode;
		Scores.Clear();
		Names.Clear();
		SuddenDeathPlayers.Clear();
		RoundNumber = 0;
		ContinueRounds = false;
	}

	public static string Label(MatchMode mode) {
		return mode == MatchMode.Rounds ? "ROUNDS" : "DEATHMATCH";
	}

	public static string Description(MatchMode mode) {
		return mode == MatchMode.Rounds
			? "1 hull. Destroyed ships eject a pilot who rebuilds in 4 s. Only pilot kills score. First to 5 wins."
			: $"{DeathmatchSeconds} seconds, 3 health, respawn after 3 s. Most kills wins.";
	}

	// The next map for Rounds mode: the following entry in MapCatalog, wrapping around.
	public static string NextMapScene(string currentScene) {
		int index = -1;
		for (int i = 0; i < MapCatalog.Maps.Length; i++) {
			if (MapCatalog.Maps[i].sceneName == currentScene) index = i;
		}
		return MapCatalog.Maps[(index + 1) % MapCatalog.Maps.Length].sceneName;
	}
}

// Ends the current session and goes back to the lobby (or reloads this scene when the build has no lobby).
public static class SessionExit {
	// True from the moment this player chooses to leave until the next scene has loaded, so the
	// disconnect that follows is not mistaken for the host leaving.
	public static bool IsLeaving { get; private set; }

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		IsLeaving = false;
	}

	public static void Leave() {
		if (IsLeaving) return;
		IsLeaving = true;
		Time.timeScale = 1f; // in case a paused practice match is left from its menu
		UnityEngine.SceneManagement.SceneManager.sceneLoaded += DoneLeaving;

		Unity.Netcode.NetworkManager nm = Unity.Netcode.NetworkManager.Singleton;
		if (nm != null && nm.IsListening) nm.Shutdown();
		if (GameSessionManager.Instance != null) GameSessionManager.Instance.QuitGame();
		MatchRules.ContinueRounds = false;

		string lobby = SceneName.LobbyScene.ToString();
		string target = Application.CanStreamedLevelBeLoaded(lobby) ? lobby : UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
		// Load straight away (the new scene still fades in). Waiting for a fade-out first could leave the
		// player stuck in the dead match if the fade never finished.
		UnityEngine.SceneManagement.SceneManager.LoadScene(target);
	}

	private static void DoneLeaving(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) {
		UnityEngine.SceneManagement.SceneManager.sceneLoaded -= DoneLeaving;
		IsLeaving = false;
	}
}
