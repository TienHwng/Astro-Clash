using UnityEngine;

public enum BotLevel : byte {
	Easy,
	Normal,
	Hard
}

// How a bot of each level plays: slower reactions and wider misses for Easy, sharper for Hard.
public struct BotProfile {
	public float thinkInterval;
	public float aimError;      // degrees
	public float leadFactor;    // how much of the target's movement it predicts (0..1)
	public float shotDelayMin;
	public float shotDelayMax;
	public float engageRange;
	public float dashChance;    // per decision while an enemy is close
	public float itemDelay;
	public float dodgeChance; // chance to evade a bullet that would hit (FR-21 Evade, chapter 2 Table 2.28)
}

// Shared rules for AI pilots. Bots are ships the host spawns and flies itself. They are owned by the host, so
// they use their own player ids (from BotIdBase up) for scoring, damage and respawning instead of OwnerClientId.
public static class Bots {
	public const ulong BotIdBase = 1_000_000UL;
	public const int MaxBots = 7;

	private const string LanCountKey = "Bots.LanCount";
	private const string PracticeCountKey = "Bots.PracticeCount";
	private const int DefaultPracticeCount = 3;
	private const string LevelKey = "Bots.Level";

	// The level bots play at in the next match. Set by the lobby or the LAN window before hosting.
	public static BotLevel Level { get; set; } = BotLevel.Normal;

	// The level last chosen on this device.
	public static BotLevel SavedLevel {
		get => (BotLevel)Mathf.Clamp(PlayerPrefs.GetInt(LevelKey, (int)BotLevel.Normal), 0, 2);
		set {
			PlayerPrefs.SetInt(LevelKey, (int)value);
			PlayerPrefs.Save();
		}
	}

	public static BotLevel NextLevel(BotLevel level) {
		return level == BotLevel.Easy ? BotLevel.Normal : level == BotLevel.Normal ? BotLevel.Hard : BotLevel.Easy;
	}

	public static string LevelLabel(BotLevel level) {
		return level == BotLevel.Easy ? "EASY" : level == BotLevel.Hard ? "HARD" : "NORMAL";
	}

	public static Color LevelColor(BotLevel level) {
		return level == BotLevel.Easy ? PixelUI.Green : level == BotLevel.Hard ? PixelUI.Red : PixelUI.Orange;
	}

	public static BotProfile Profile(BotLevel level) {
		switch (level) {
			case BotLevel.Easy:
				return new BotProfile { thinkInterval = 0.25f, aimError = 15f, leadFactor = 0.2f, shotDelayMin = 0.8f, shotDelayMax = 1.3f,
					engageRange = 16f, dashChance = 0.08f, itemDelay = 3f, dodgeChance = 0.2f };
			case BotLevel.Hard:
				return new BotProfile { thinkInterval = 0.07f, aimError = 3f, leadFactor = 0.95f, shotDelayMin = 0.28f, shotDelayMax = 0.5f,
					engageRange = 26f, dashChance = 0.4f, itemDelay = 0.6f, dodgeChance = 0.85f };
			default:
				return new BotProfile { thinkInterval = 0.12f, aimError = 7f, leadFactor = 0.7f, shotDelayMin = 0.4f, shotDelayMax = 0.8f,
					engageRange = 22f, dashChance = 0.25f, itemDelay = 1.2f, dodgeChance = 0.5f };
		}
	}

	// How many bots the host adds when the next match starts. Set by the lobby or the LAN window before hosting.
	public static int RequestedBots { get; set; }

	// The bot count last chosen in a LAN window, remembered on this device.
	public static int SavedLanCount {
		get => Mathf.Clamp(PlayerPrefs.GetInt(LanCountKey, 0), 0, MaxBots);
		set {
			PlayerPrefs.SetInt(LanCountKey, Mathf.Clamp(value, 0, MaxBots));
			PlayerPrefs.Save();
		}
	}

	// The bot count last chosen in the Practice setup (at least one), remembered on this device.
	public static int SavedPracticeCount {
		get => Mathf.Clamp(PlayerPrefs.GetInt(PracticeCountKey, DefaultPracticeCount), 1, MaxBots);
		set {
			PlayerPrefs.SetInt(PracticeCountKey, Mathf.Clamp(value, 1, MaxBots));
			PlayerPrefs.Save();
		}
	}

	public static bool IsBot(ulong playerId) {
		return playerId >= BotIdBase && playerId < BotIdBase + 1000UL;
	}

	public static ulong IdFor(int index) {
		return BotIdBase + (ulong)index;
	}

	public static string DisplayName(ulong playerId) {
		return IsBot(playerId) ? $"Bot {playerId - BotIdBase + 1}" : $"Player {playerId}";
	}
}
