using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerMatchData {
	public int kills;
	public string name;
	public PlayerMatchData() {
		kills = 0;
	}
}

public enum MatchPhase : byte {
	Waiting,
	Playing,
	Ended
}

public class MatchSnapshot {
	public const ulong NoWinner = ulong.MaxValue;

	public MatchPhase phase;
	public MatchMode mode;
	public float timeLeft;
	// Quick Match: the match winner. Classic: the round's survivor, or the match winner when matchOver is set.
	public ulong winnerId = NoWinner;
	public int round;
	public bool matchOver;
	public float arenaScale = 1f;
	public float countdown;     // seconds of the start countdown left when this was sent
	public bool suddenDeath;    // Classic: a sudden death is being played or comes next
	public string[] names = Array.Empty<string>();

	// The display name for a player id, falling back to "Player N" / "Bot N".
	public string NameOf(ulong playerId) {
		for (int i = 0; i < playerIds.Length && i < names.Length; i++) {
			if (playerIds[i] == playerId && !string.IsNullOrEmpty(names[i])) return names[i];
		}
		return Bots.DisplayName(playerId);
	}

	public int ScoreOf(ulong playerId) {
		for (int i = 0; i < playerIds.Length && i < kills.Length; i++) {
			if (playerIds[i] == playerId) return kills[i];
		}
		return 0;
	}
	public ulong[] playerIds = Array.Empty<ulong>();
	public int[] kills = Array.Empty<int>();
}

public enum KillKind : byte {
	Kill,      // a player took out another player (Quick Match kill or Classic pilot kill)
	ShipDown,  // Classic: a ship's hull was destroyed and its pilot ejected
	Self,      // a player destroyed themselves
	Crash      // no player gets the credit
}

public class MatchManager : MonoBehaviour {
	// Quick Match length comes from MatchRules.QuickMatchSeconds (30 to 120 seconds).
	private static float MatchDuration => MatchRules.QuickMatchSeconds;
	private const string StateMessageName = "MatchState";
	private const string KillMessageName = "KillFeed";
	private const int MaxSnapshotPlayers = 64;

	public static MatchManager Instance { get; private set; }

	// Raised on the host when the state changes and on clients when a state message arrives.
	public static event Action<MatchSnapshot> StateChanged;

	// The most recent match state on this machine (names and scores for name tags and the kill feed).
	public static MatchSnapshot LatestSnapshot { get; private set; }

	// Every machine: someone was taken out. (killer id, victim id, kind)
	public static event Action<ulong, ulong, KillKind> KillHappened;

	// Every machine: a player took out several others without dying in between. (player id, streak length)
	public static event Action<ulong, int> StreakHappened;

	// Ships wait this long at the start of every match and round: they can aim, but not shoot, dash or use items.
	public const float CountdownSeconds = 3f;

	// Online, the host loads the map first and the others arrive a few seconds later through Relay. The match waits
	// until this many human players have their ship, or until WaitForPlayersSeconds pass (someone failed to join).
	// Set by the host before loading the map; 0 or 1 means no wait (Practice, LAN, where everyone is already connected).
	public static int ExpectedHumans { get; set; }
	public const float WaitForPlayersSeconds = 15f;
	private float waitingSince = -1f;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetExpectedHumans() {
		ExpectedHumans = 0;
	}

	private int RegisteredHumans() {
		int humans = 0;
		foreach (ulong id in players.Keys) if (!Bots.IsBot(id)) humans++;
		return humans;
	}

	// Server: start the first countdown once everyone expected is in, or after the wait runs out.
	private void TryStartMatch() {
		if (phase != MatchPhase.Waiting || players.Count == 0) return;
		if (waitingSince < 0f) waitingSince = Time.time;

		bool everyoneIn = RegisteredHumans() >= ExpectedHumans;
		bool waitedTooLong = Time.time - waitingSince >= WaitForPlayersSeconds;
		if (!everyoneIn && !waitedTooLong) return;

		if (!everyoneIn) Debug.LogWarning($"[Match] Started without everyone: {RegisteredHumans()} of {ExpectedHumans} players joined.");
		ExpectedHumans = 0; // the next match (rematch) starts with whoever is here
		StartMatch();
	}

	private int playerCount = 0;
	private Dictionary<ulong, ShipNetwork> players = new Dictionary<ulong, ShipNetwork>();
	private Dictionary<ulong, PlayerMatchData> playerMatchData = new Dictionary<ulong, PlayerMatchData>();

	private MatchPhase phase = MatchPhase.Waiting;
	private float timeLeft = MatchDuration;
	private ulong winnerId = MatchSnapshot.NoWinner;
	private int lastBroadcastSecond = -1;
	private CustomMessagingManager registeredMessaging;

	// Classic mode
	private bool matchOver;
	private bool restarting;
	private float roundStartedAt;
	private float roundEndsAt = -1f;
	private float countdownEndsAt;
	private bool countdownAnnounced;
	private readonly Dictionary<ulong, int> streaks = new Dictionary<ulong, int>();
	private float nextKeepAliveAt;

	public int PlayerCount => playerCount;
	// Also true while waiting for the other players: ships can aim but not shoot or dash before FIGHT!
	public bool IsCountingDown => phase == MatchPhase.Waiting || (phase == MatchPhase.Playing && Time.time < countdownEndsAt);
	public bool IsPlaying => phase == MatchPhase.Playing && !IsCountingDown;

	private void Awake() {
		if (Instance != null) {
			Destroy(this.gameObject);
			return;
		}
		Instance = this;
		LatestSnapshot = null;
		StateChanged += RememberSnapshot;
		gameObject.AddComponent<MatchHud>();
		gameObject.AddComponent<MobileControls>();
		gameObject.AddComponent<ItemSystem>();
		gameObject.AddComponent<PlayerStatusHud>();
		gameObject.AddComponent<ArenaBounds>();
		gameObject.AddComponent<EdgeIndicators>();
		gameObject.AddComponent<HitDirectionIndicator>();
		gameObject.AddComponent<FlightSchool>();
		gameObject.AddComponent<MatchStatsTracker>();
		gameObject.AddComponent<RematchVotes>();
	}

	private static void RememberSnapshot(MatchSnapshot snapshot) {
		LatestSnapshot = snapshot;
	}

	private void OnDestroy() {
		StateChanged -= RememberSnapshot;
		if (Instance == this) Instance = null;
		UnregisterHandler();
	}

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening) return;

		EnsureHandlerRegistered(nm);

		if (nm.IsServer && phase == MatchPhase.Waiting) TryStartMatch();
		if (!nm.IsServer || phase != MatchPhase.Playing) return;

		// Hold everything until the countdown is over, then tell everyone the fight is on.
		if (IsCountingDown) return;
		if (!countdownAnnounced) {
			countdownAnnounced = true;
			BroadcastState();
		}

		if (MatchRules.Mode == MatchMode.Classic) {
			CheckRoundEnd();
			if (phase == MatchPhase.Playing && Time.time >= nextKeepAliveAt) BroadcastState();
			return;
		}

		timeLeft -= Time.deltaTime;
		if (timeLeft <= 0f) {
			EndMatch();
			return;
		}

		int second = Mathf.CeilToInt(timeLeft);
		if (second != lastBroadcastSecond) {
			lastBroadcastSecond = second;
			BroadcastState();
		}
	}

	public void RegisterPlayer(ulong playerId, ShipNetwork player) {
		if (!NetworkManager.Singleton.IsServer) return;

		// A respawned ship is a new object, so always keep the latest reference.
		bool isNewPlayer = !players.ContainsKey(playerId);
		players[playerId] = player;
		if (!isNewPlayer) return;

		if (!playerMatchData.ContainsKey(playerId)) playerMatchData.Add(playerId, new PlayerMatchData());
		playerCount++;
		if (!MatchRules.Scores.ContainsKey(playerId)) MatchRules.Scores[playerId] = 0;

		Debug.Log($"Registered player {playerId}");

		if (phase == MatchPhase.Waiting) TryStartMatch();
	}

	public void OnPlayerDied(ulong playerId, ulong killerId) {
		if (!NetworkManager.Singleton.IsServer) return;
		if (!players.ContainsKey(playerId)) return;
		if (phase != MatchPhase.Playing) return;

		KillKind kind = killerId == playerId ? KillKind.Self : players.ContainsKey(killerId) ? KillKind.Kill : KillKind.Crash;

		// Streaks: kills in a row without dying.
		streaks[playerId] = 0;
		int streak = 0;
		if (kind == KillKind.Kill) {
			streak = (streaks.TryGetValue(killerId, out int current) ? current : 0) + 1;
			streaks[killerId] = streak;
		}
		BroadcastKill(killerId, playerId, kind, streak);

		if (MatchRules.Mode == MatchMode.Classic) {
			// The pilot is gone: the player is out until the next round. A pilot kill scores; killing yourself costs a point.
			if (killerId == playerId) {
				MatchRules.Scores[playerId] = Mathf.Max(0, MatchRules.Scores[playerId] - 1);
			} else if (players.ContainsKey(killerId)) {
				MatchRules.Scores[killerId] = MatchRules.Scores.TryGetValue(killerId, out int score) ? score + 1 : 1;
			}
			BroadcastState();
			return;
		}

		if (players.ContainsKey(killerId)) {
			playerMatchData[killerId].kills++;
			BroadcastState();
		}
		StartCoroutine(PlayerSpawner.Instance.RespawnPlayer(playerId));
	}

	// Classic: a hull was destroyed (the pilot ejected). Only shown in the kill feed; it does not score.
	public void ReportShipDown(ulong playerId, ulong killerId) {
		if (!NetworkManager.Singleton.IsServer || phase != MatchPhase.Playing) return;
		BroadcastKill(killerId, playerId, killerId == playerId ? KillKind.Self : players.ContainsKey(killerId) ? KillKind.ShipDown : KillKind.Crash, 0);
	}

	private void BroadcastKill(ulong killerId, ulong victimId, KillKind kind, int streak) {
		// Names first, so the feed on every machine can show who it was.
		BroadcastState();
		RaiseKill(killerId, victimId, kind, streak);

		NetworkManager nm = NetworkManager.Singleton;
		if (nm.CustomMessagingManager == null) return;
		using FastBufferWriter writer = new FastBufferWriter(18, Allocator.Temp);
		writer.WriteValueSafe(killerId);
		writer.WriteValueSafe(victimId);
		writer.WriteValueSafe((byte)kind);
		writer.WriteValueSafe((byte)Mathf.Min(streak, 255));
		nm.CustomMessagingManager.SendNamedMessageToAll(KillMessageName, writer);
	}

	private static void RaiseKill(ulong killerId, ulong victimId, KillKind kind, int streak) {
		KillHappened?.Invoke(killerId, victimId, kind);
		if (streak >= 2) StreakHappened?.Invoke(killerId, streak);
	}

	private void OnKillMessage(ulong senderId, FastBufferReader reader) {
		if (NetworkManager.Singleton.IsServer) return;
		reader.ReadValueSafe(out ulong killerId);
		reader.ReadValueSafe(out ulong victimId);
		reader.ReadValueSafe(out byte kind);
		reader.ReadValueSafe(out byte streak);
		RaiseKill(killerId, victimId, (KillKind)kind, streak);
	}

	// Classic: the round ends one second after only one pilot (or none) is left.
	private void CheckRoundEnd() {
		if (restarting || players.Count < 2 || Time.time - roundStartedAt < 2f) return;

		int alive = 0;
		foreach (ShipNetwork ship in players.Values) {
			if (ship != null && ship.IsSpawned) alive++;
		}

		if (alive > 1) {
			roundEndsAt = -1f;
			return;
		}
		if (roundEndsAt < 0f) roundEndsAt = Time.time + MatchRules.RoundEndGraceSeconds;
		else if (Time.time >= roundEndsAt) EndRound();
	}

	private void EndRound() {
		phase = MatchPhase.Ended;
		winnerId = MatchSnapshot.NoWinner;
		foreach (var pair in players) {
			if (pair.Value != null && pair.Value.IsSpawned) winnerId = pair.Key;
		}

		if (MatchRules.SuddenDeath) {
			// A sudden-death round: the surviving finalist wins the match. Nobody survived: play it again.
			matchOver = winnerId != MatchSnapshot.NoWinner && MatchRules.SuddenDeathPlayers.Contains(winnerId);
			if (matchOver) MatchRules.SuddenDeathPlayers.Clear();
			BroadcastState();
			return;
		}

		// The match ends after a round in which one player has a unique top score at or above the target.
		// A tie at or above the target sends only the tied players into a sudden-death round.
		ulong champion = MatchSnapshot.NoWinner;
		int best = -1;
		bool tied = false;
		foreach (var pair in MatchRules.Scores) {
			if (pair.Value > best) {
				best = pair.Value;
				champion = pair.Key;
				tied = false;
			} else if (pair.Value == best) {
				tied = true;
			}
		}
		matchOver = !tied && best >= MatchRules.TargetScore;
		if (matchOver) winnerId = champion;
		if (tied && best >= MatchRules.TargetScore) {
			foreach (var pair in MatchRules.Scores) {
				if (pair.Value == best) MatchRules.SuddenDeathPlayers.Add(pair.Key);
			}
		}

		BroadcastState();
	}

	// Host only: size the arena for the pilots taking part (connected players plus bots). The arena only grows
	// during a match; `allowShrink` is for a fresh start.
	public void ServerSizeArena(bool allowShrink) {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsServer || ArenaBounds.Instance == null) return;

		float target = ArenaBounds.ScaleFor(nm.ConnectedClientsList.Count + Bots.RequestedBots);
		if (!allowShrink) target = Mathf.Max(target, ArenaBounds.CurrentScale);
		if (Mathf.Approximately(target, ArenaBounds.CurrentScale)) return;

		ArenaBounds.Instance.SetScale(target);
		if (phase != MatchPhase.Waiting) BroadcastState();
	}

	// Host only, Classic: carry the scores over and play the next round on the next map.
	public void ServerNextRound() {
		NetworkManager nm = NetworkManager.Singleton;
		if (!nm.IsServer || MatchRules.Mode != MatchMode.Classic || phase != MatchPhase.Ended || matchOver) return;

		MatchRules.RoundNumber++;
		MatchRules.ContinueRounds = true;

		// Player ships survive scene loads, so clear them first; the next map spawns everyone fresh.
		foreach (ShipNetwork ship in players.Values) {
			if (ship != null && ship.IsSpawned) ship.NetworkObject.Despawn();
		}

		string next = MatchRules.NextMapScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
		ScreenFx.FadeOutThen(() => nm.SceneManager.LoadScene(next, UnityEngine.SceneManagement.LoadSceneMode.Single));
	}

	public List<ulong> GetPlayerIds() {
		if (!NetworkManager.Singleton.IsServer) return new List<ulong>();
		List<ulong> playerIdList = new List<ulong>();
		foreach (var playerId in players.Keys) {
			playerIdList.Add(playerId);
		}
		return playerIdList;
	}

	public ShipNetwork GetPlayer(ulong playerId) {
		if (!NetworkManager.Singleton.IsServer) return null;
		if (!players.ContainsKey(playerId)) return null;
		return players[playerId];
	}

	// Host only: called by the Play Again button once the match has ended.
	public void ServerRestartMatch() {
		if (!NetworkManager.Singleton.IsServer) return;
		if (phase != MatchPhase.Ended) return;

		StartCoroutine(RestartRoutine());
	}

	private IEnumerator RestartRoutine() {
		restarting = true;
		foreach (var data in playerMatchData.Values) {
			data.kills = 0;
		}
		// Play Again in Classic mode starts a whole new match: round 1, everyone back to 0 points.
		MatchRules.ContinueRounds = false;
		MatchRules.SuddenDeathPlayers.Clear();
		streaks.Clear();

		foreach (var ship in players.Values) {
			if (ship != null && ship.IsSpawned) ship.NetworkObject.Despawn();
		}

		// Let the despawn go through before spawning the new ships.
		yield return null;

		// Players may have left since the last match, so the arena can shrink again.
		ServerSizeArena(true);

		foreach (var playerId in new List<ulong>(players.Keys)) {
			PlayerSpawner.Instance.EnsurePlayerSpawned(playerId);
		}

		StartMatch();
		restarting = false;
	}

	private void StartMatch() {
		phase = MatchPhase.Playing;
		timeLeft = MatchDuration;
		winnerId = MatchSnapshot.NoWinner;
		matchOver = false;
		countdownEndsAt = Time.time + CountdownSeconds;
		countdownAnnounced = false;
		roundStartedAt = countdownEndsAt;
		roundEndsAt = -1f;
		streaks.Clear();

		if (MatchRules.Mode == MatchMode.Classic) {
			if (MatchRules.ContinueRounds) {
				MatchRules.ContinueRounds = false;
				// Players sitting out a sudden death have no ship here; keep them on the scoreboard anyway.
				foreach (var pair in MatchRules.Scores) {
					if (playerMatchData.ContainsKey(pair.Key)) continue;
					playerMatchData.Add(pair.Key, new PlayerMatchData {
						name = MatchRules.Names.TryGetValue(pair.Key, out string name) ? name : null
					});
				}
			} else {
				MatchRules.Scores.Clear();
				foreach (ulong id in players.Keys) MatchRules.Scores[id] = 0;
				MatchRules.RoundNumber = 1;
			}
		}
		lastBroadcastSecond = Mathf.CeilToInt(timeLeft);
		BroadcastState();

		if (ItemSystem.Instance != null) ItemSystem.Instance.ServerResetItems();
	}

	private void EndMatch() {
		phase = MatchPhase.Ended;
		timeLeft = 0f;
		winnerId = DetermineWinner();
		BroadcastState();
	}

	// Most kills wins. A tie for the top spot, or nobody scoring, is a draw.
	private ulong DetermineWinner() {
		ulong best = MatchSnapshot.NoWinner;
		int bestKills = 0;
		bool tied = false;

		foreach (var pair in playerMatchData) {
			int kills = pair.Value.kills;
			if (kills > bestKills) {
				bestKills = kills;
				best = pair.Key;
				tied = false;
			} else if (kills == bestKills && best != MatchSnapshot.NoWinner) {
				tied = true;
			}
		}

		return tied ? MatchSnapshot.NoWinner : best;
	}

	private MatchSnapshot BuildSnapshot() {
		bool classic = MatchRules.Mode == MatchMode.Classic;
		MatchSnapshot snapshot = new MatchSnapshot {
			phase = phase,
			mode = MatchRules.Mode,
			timeLeft = classic ? 0f : Mathf.Max(0f, timeLeft),
			winnerId = winnerId,
			round = classic ? MatchRules.RoundNumber : 0,
			arenaScale = ArenaBounds.CurrentScale,
			countdown = phase == MatchPhase.Playing ? Mathf.Max(0f, countdownEndsAt - Time.time) : 0f,
			suddenDeath = classic && MatchRules.SuddenDeath,
			matchOver = classic ? matchOver : phase == MatchPhase.Ended,
			playerIds = new ulong[playerMatchData.Count],
			kills = new int[playerMatchData.Count],
			names = new string[playerMatchData.Count]
		};

		// `kills` holds kills in Quick Match and points in Classic.
		int i = 0;
		foreach (var pair in playerMatchData) {
			// Keep the last known name, so a player who is respawning still shows up by name.
			if (players.TryGetValue(pair.Key, out ShipNetwork ship) && ship != null && ship.IsSpawned) pair.Value.name = ship.PlayerName;
			if (!string.IsNullOrEmpty(pair.Value.name)) MatchRules.Names[pair.Key] = pair.Value.name;
			snapshot.names[i] = string.IsNullOrEmpty(pair.Value.name) ? Bots.DisplayName(pair.Key) : pair.Value.name;
			snapshot.playerIds[i] = pair.Key;
			snapshot.kills[i] = classic ? (MatchRules.Scores.TryGetValue(pair.Key, out int score) ? score : 0) : pair.Value.kills;
			i++;
		}
		return snapshot;
	}

	private void BroadcastState() {
		NetworkManager nm = NetworkManager.Singleton;
		MatchSnapshot snapshot = BuildSnapshot();
		nextKeepAliveAt = Time.time + 1f;

		// The host never receives its own message, so feed its HUD directly.
		StateChanged?.Invoke(snapshot);

		if (nm.CustomMessagingManager == null) return;

		int count = snapshot.playerIds.Length;
		// Names make the size vary, so let the buffer grow as needed.
		using FastBufferWriter writer = new FastBufferWriter(64 + count * 24, Allocator.Temp, 64 + count * 200);
		writer.WriteValueSafe((byte)snapshot.phase);
		writer.WriteValueSafe((byte)snapshot.mode);
		writer.WriteValueSafe(snapshot.timeLeft);
		writer.WriteValueSafe(snapshot.winnerId);
		writer.WriteValueSafe(snapshot.round);
		writer.WriteValueSafe(snapshot.matchOver);
		writer.WriteValueSafe(snapshot.arenaScale);
		writer.WriteValueSafe(snapshot.countdown);
		writer.WriteValueSafe(snapshot.suddenDeath);
		writer.WriteValueSafe(count);
		for (int i = 0; i < count; i++) {
			writer.WriteValueSafe(snapshot.playerIds[i]);
			writer.WriteValueSafe(snapshot.kills[i]);
			writer.WriteValueSafe(snapshot.names[i] ?? string.Empty);
		}
		nm.CustomMessagingManager.SendNamedMessageToAll(StateMessageName, writer);
	}

	private void OnStateMessage(ulong senderId, FastBufferReader reader) {
		if (NetworkManager.Singleton.IsServer) return;

		reader.ReadValueSafe(out byte phaseByte);
		reader.ReadValueSafe(out byte modeByte);
		reader.ReadValueSafe(out float time);
		reader.ReadValueSafe(out ulong winner);
		reader.ReadValueSafe(out int round);
		reader.ReadValueSafe(out bool over);
		reader.ReadValueSafe(out float arenaScale);
		reader.ReadValueSafe(out float countdown);
		reader.ReadValueSafe(out bool suddenDeath);
		reader.ReadValueSafe(out int count);
		if (count < 0 || count > MaxSnapshotPlayers) return;

		MatchSnapshot snapshot = new MatchSnapshot {
			phase = (MatchPhase)phaseByte,
			mode = (MatchMode)modeByte,
			timeLeft = time,
			winnerId = winner,
			round = round,
			matchOver = over,
			arenaScale = arenaScale,
			countdown = countdown,
			suddenDeath = suddenDeath,
			playerIds = new ulong[count],
			kills = new int[count],
			names = new string[count]
		};
		for (int i = 0; i < count; i++) {
			reader.ReadValueSafe(out snapshot.playerIds[i]);
			reader.ReadValueSafe(out snapshot.kills[i]);
			reader.ReadValueSafe(out snapshot.names[i]);
		}

		if (ArenaBounds.Instance != null) ArenaBounds.Instance.SetScale(snapshot.arenaScale);

		StateChanged?.Invoke(snapshot);
	}

	// CustomMessagingManager only exists after the network has started, so register lazily.
	private void EnsureHandlerRegistered(NetworkManager nm) {
		if (nm.CustomMessagingManager == null || nm.CustomMessagingManager == registeredMessaging) return;

		nm.CustomMessagingManager.RegisterNamedMessageHandler(StateMessageName, OnStateMessage);
		nm.CustomMessagingManager.RegisterNamedMessageHandler(KillMessageName, OnKillMessage);
		registeredMessaging = nm.CustomMessagingManager;
	}

	private void UnregisterHandler() {
		if (registeredMessaging == null) return;
		if (NetworkManager.Singleton != null && NetworkManager.Singleton.CustomMessagingManager == registeredMessaging) {
			registeredMessaging.UnregisterNamedMessageHandler(StateMessageName);
			registeredMessaging.UnregisterNamedMessageHandler(KillMessageName);
		}
		registeredMessaging = null;
	}
}
