using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The local match history (FR-25, FR-26; chapter 5 "match-history.json"). Every device records its own player's
// result when a match ends, so it works offline, on LAN and online alike. The file is also the upload queue for the
// backend: a record keeps uploaded = false until the backend accepts it, so nothing is lost when the app restarts.
// Writes go to a temporary file first and then replace the old one, so a crash mid-write cannot corrupt the history.
public static class MatchHistory {
	public const int MaxRecords = 100;
	private const string FileName = "match-history.json";

	[Serializable]
	public class Record {
		public string matchId;       // unique per record on this device
		public string playedAtUtc;   // ISO 8601
		public string mode;          // "QuickMatch" or "Classic"
		public string map;           // display name of the map
		public string connection;    // "VS BOTS", "LAN" or "ONLINE"
		public int players;          // ships in the match, bots included
		public int placement;        // 1 = winner
		public bool won;
		public int score;            // kills (Quick Match) or points (Classic)
		public int kills;
		public int deaths;
		public int accuracy;         // percent
		public bool uploaded;        // false until the backend accepts it (upload queue)
	}

	[Serializable]
	private class FileData {
		public int version = 1;
		public List<Record> records = new List<Record>();
	}

	private static FileData data;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		data = null;
	}

	private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

	// Newest first.
	public static IReadOnlyList<Record> Records {
		get {
			Load();
			return data.records;
		}
	}

	public static void Add(Record record) {
		if (record == null) return;
		Load();
		data.records.Insert(0, record);
		if (data.records.Count > MaxRecords) data.records.RemoveRange(MaxRecords, data.records.Count - MaxRecords);
		Save();
	}

	// Totals for one mode, for the history screen (FR-26).
	public static void Totals(string mode, out int matches, out int wins, out int kills) {
		matches = wins = kills = 0;
		foreach (Record record in Records) {
			if (record.mode != mode) continue;
			matches++;
			if (record.won) wins++;
			kills += record.kills;
		}
	}

	public static int PendingUploads {
		get {
			int count = 0;
			foreach (Record record in Records) if (!record.uploaded) count++;
			return count;
		}
	}

	private static void Load() {
		if (data != null) return;
		data = new FileData();
		try {
			if (!File.Exists(FilePath)) return;
			FileData loaded = JsonUtility.FromJson<FileData>(File.ReadAllText(FilePath));
			if (loaded != null && loaded.records != null) data = loaded;
		}
		catch (Exception e) {
			// A damaged file must not stop the game; it is set aside so the next save starts clean.
			Debug.LogWarning($"[History] Could not read the match history: {e.Message}");
			try { File.Move(FilePath, FilePath + ".bad"); } catch (Exception) { }
		}
	}

	private static void Save() {
		try {
			string temp = FilePath + ".tmp";
			File.WriteAllText(temp, JsonUtility.ToJson(data));
			if (File.Exists(FilePath)) File.Delete(FilePath);
			File.Move(temp, FilePath);
		}
		catch (Exception e) {
			Debug.LogWarning($"[History] Could not save the match history: {e.Message}");
		}
	}
}
