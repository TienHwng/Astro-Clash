using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The player's career on this device: total XP, pilot rank, lifetime numbers and the last matches played.
// Every finished match (Quick Match, or the last round of Classic; practice, LAN and online alike) adds XP:
// for finishing, per takedown, for winning, for earning a title, plus a bonus for the first match of the day.
// The XP crosses rank thresholds (CADET -> PILOT -> ... -> LEGEND), which the result screen celebrates.
//
// Offline-first: the record is kept in PlayerPrefs as JSON, so it works with no network. Each match in the
// history has `synced = false` until the backend (profile and match history, PROJECT_BRIEF section 5) takes it.
// The XP rules and rank thresholds are balance numbers, so they live in CareerSettingsSO.
public static class PilotCareer {
	private const string SaveKey = "Career.Data";
	private const string SettingsResource = "CareerSettings";

	private static readonly string[] RankNames = { "CADET", "PILOT", "OFFICER", "ACE", "VETERAN", "COMMANDER", "LEGEND" };
	private static readonly Color[] RankColors = {
		PixelUI.Muted, PixelUI.Cyan, PixelUI.Green, PixelUI.Yellow, PixelUI.Orange, PixelUI.Red, PixelUI.Purple
	};

	[Serializable]
	public class MatchRecord {
		public string playedAtUtc;   // ISO 8601
		public int mode;             // MatchMode value
		public int players;          // people and bots in the match
		public bool won;
		public int kills;
		public int deaths;
		public int shots;
		public int hits;
		public int items;
		public int xp;
		public bool synced;          // set once the backend has stored this match
	}

	[Serializable]
	private class CareerData {
		public int xp;
		public int matches;
		public int wins;
		public int kills;
		public int deaths;
		public int shots;
		public int hits;
		public int items;
		public int bestKills;
		public string lastBonusDay;  // local date (yyyy-MM-dd) of the last daily bonus
		public List<MatchRecord> history = new List<MatchRecord>();
	}

	// One line of the reward list on the result screen ("+15 x3  Takedowns").
	public struct RewardLine {
		public string text;
		public int xp;
	}

	// What one finished match gave: the lines, and the XP before and after.
	public class Reward {
		public int oldXp;
		public int newXp;
		public readonly List<RewardLine> lines = new List<RewardLine>();
		public int Gained => newXp - oldXp;

		internal void Add(string text, int xp) {
			if (xp > 0) lines.Add(new RewardLine { text = text, xp = xp });
		}
	}

	private static CareerData data;
	private static CareerSettingsSO settings;

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		data = null;
		settings = null;
	}

	private static CareerSettingsSO Settings {
		get {
			if (settings == null) {
				settings = Resources.Load<CareerSettingsSO>(SettingsResource);
				if (settings == null) settings = ScriptableObject.CreateInstance<CareerSettingsSO>(); // the defaults
			}
			return settings;
		}
	}

	private static CareerData Data {
		get {
			if (data != null) return data;
			string json = PlayerPrefs.GetString(SaveKey, string.Empty);
			try {
				data = string.IsNullOrEmpty(json) ? new CareerData() : JsonUtility.FromJson<CareerData>(json);
			} catch (ArgumentException) {
				data = null; // a damaged save starts a fresh career rather than breaking the menu
			}
			if (data == null) data = new CareerData();
			if (data.history == null) data.history = new List<MatchRecord>();
			return data;
		}
	}

	private static string Today => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	public static int Xp => Data.xp;
	public static int Matches => Data.matches;
	public static int Wins => Data.wins;
	public static int Kills => Data.kills;
	public static IReadOnlyList<MatchRecord> History => Data.history;

	// True until a match is finished today: the menu advertises the bonus, the result screen pays it.
	public static bool DailyBonusReady => Data.lastBonusDay != Today;
	public static int DailyBonusXp => Settings.dailyBonusXp;

	// ---- Ranks ----------------------------------------------------------------------------------------------

	private static int[] Thresholds {
		get {
			int[] xp = Settings.rankXp;
			return xp != null && xp.Length > 0 ? xp : new[] { 0 };
		}
	}

	public static int RankCount => Mathf.Min(Thresholds.Length, RankNames.Length);

	public static int RankAt(int xp) {
		int[] thresholds = Thresholds;
		int rank = 0;
		for (int i = 1; i < RankCount; i++) {
			if (xp >= thresholds[i]) rank = i;
		}
		return rank;
	}

	public static string RankName(int rank) => RankNames[Mathf.Clamp(rank, 0, RankNames.Length - 1)];
	public static Color RankColor(int rank) => RankColors[Mathf.Clamp(rank, 0, RankColors.Length - 1)];
	public static bool IsTopRank(int rank) => rank >= RankCount - 1;

	// XP where this rank starts, and where the next one starts (the same number at the top rank).
	public static int RankStartXp(int rank) => Thresholds[Mathf.Clamp(rank, 0, RankCount - 1)];
	public static int NextRankXp(int rank) => IsTopRank(rank) ? RankStartXp(rank) : Thresholds[rank + 1];

	// How full the bar is inside the current rank, 0 to 1 (always full at the top rank).
	public static float RankProgress(int xp) {
		int rank = RankAt(xp);
		if (IsTopRank(rank)) return 1f;
		int start = RankStartXp(rank);
		return Mathf.Clamp01((xp - start) / (float)Mathf.Max(1, NextRankXp(rank) - start));
	}

	// ---- Recording a match ----------------------------------------------------------------------------------

	// Called once when a match finishes on this device. Reads this player's numbers from MatchStats.
	public static Reward RecordMatch(MatchMode mode, bool won, int players) {
		CareerData career = Data;
		CareerSettingsSO rules = Settings;
		Reward reward = new Reward { oldXp = career.xp };

		reward.Add(Loc.T("Match complete"), rules.matchXp);
		if (MatchStats.Kills > 0) reward.Add(Loc.F("Takedowns x{0}", MatchStats.Kills), MatchStats.Kills * rules.killXp);
		if (won) reward.Add(Loc.T("Victory"), rules.winXp);
		string title = MatchStats.Title(out _);
		if (title != "ROOKIE") reward.Add(Loc.F("Title: {0}", Loc.T(title)), rules.titleXp);
		if (career.lastBonusDay != Today) {
			career.lastBonusDay = Today;
			reward.Add(Loc.T("First match today"), rules.dailyBonusXp);
		}

		int gained = 0;
		foreach (RewardLine line in reward.lines) gained += line.xp;
		career.xp += gained;
		reward.newXp = career.xp;

		career.matches++;
		if (won) career.wins++;
		career.kills += MatchStats.Kills;
		career.deaths += MatchStats.Deaths;
		career.shots += MatchStats.Shots;
		career.hits += MatchStats.Hits;
		career.items += MatchStats.ItemsUsed;
		career.bestKills = Mathf.Max(career.bestKills, MatchStats.Kills);

		career.history.Insert(0, new MatchRecord {
			playedAtUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
			mode = (int)mode,
			players = players,
			won = won,
			kills = MatchStats.Kills,
			deaths = MatchStats.Deaths,
			shots = MatchStats.Shots,
			hits = MatchStats.Hits,
			items = MatchStats.ItemsUsed,
			xp = gained,
			synced = false
		});
		int keep = Mathf.Max(1, rules.historyLength);
		if (career.history.Count > keep) career.history.RemoveRange(keep, career.history.Count - keep);

		Save();
		return reward;
	}

	private static void Save() {
		PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
		PlayerPrefs.Save();
	}
}
