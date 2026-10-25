using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerMatchData {
	public int kills;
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
	public float timeLeft;
	public ulong winnerId = NoWinner;
	public ulong[] playerIds = Array.Empty<ulong>();
	public int[] kills = Array.Empty<int>();
}

public class MatchManager : MonoBehaviour {
	public const float MatchDuration = 120f;
	private const string StateMessageName = "MatchState";
	private const int MaxSnapshotPlayers = 64;

	public static MatchManager Instance { get; private set; }

	// Raised on the host when the state changes and on clients when a state message arrives.
	public static event Action<MatchSnapshot> StateChanged;

	private int playerCount = 0;
	private Dictionary<ulong, ShipNetwork> players = new Dictionary<ulong, ShipNetwork>();
	private Dictionary<ulong, PlayerMatchData> playerMatchData = new Dictionary<ulong, PlayerMatchData>();

	private MatchPhase phase = MatchPhase.Waiting;
	private float timeLeft = MatchDuration;
	private ulong winnerId = MatchSnapshot.NoWinner;
	private int lastBroadcastSecond = -1;
	private CustomMessagingManager registeredMessaging;

	public int PlayerCount => playerCount;
	public bool IsPlaying => phase == MatchPhase.Playing;

	private void Awake() {
		if (Instance != null) {
			Destroy(this.gameObject);
			return;
		}
		Instance = this;
		gameObject.AddComponent<MatchHud>();
		gameObject.AddComponent<MobileControls>();
		gameObject.AddComponent<ItemSystem>();
	}

	private void OnDestroy() {
		if (Instance == this) Instance = null;
		UnregisterHandler();
	}

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening) return;

		EnsureHandlerRegistered(nm);

		if (!nm.IsServer || phase != MatchPhase.Playing) return;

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

		playerMatchData.Add(playerId, new PlayerMatchData());
		playerCount++;

		Debug.Log($"Registered player {playerId}");

		if (phase == MatchPhase.Waiting) StartMatch();
	}

	public void OnPlayerDied(ulong playerId, ulong killerId) {
		if (!NetworkManager.Singleton.IsServer) return;
		if (!players.ContainsKey(playerId)) return;
		if (phase != MatchPhase.Playing) return;

		if (players.ContainsKey(killerId)) {
			playerMatchData[killerId].kills++;
			BroadcastState();
		}
		StartCoroutine(PlayerSpawner.Instance.RespawnPlayer(playerId));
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
		foreach (var data in playerMatchData.Values) {
			data.kills = 0;
		}

		foreach (var ship in players.Values) {
			if (ship != null && ship.IsSpawned) ship.NetworkObject.Despawn();
		}

		// Let the despawn go through before spawning the new ships.
		yield return null;

		foreach (var playerId in new List<ulong>(players.Keys)) {
			PlayerSpawner.Instance.EnsurePlayerSpawned(playerId);
		}

		StartMatch();
	}

	private void StartMatch() {
		phase = MatchPhase.Playing;
		timeLeft = MatchDuration;
		winnerId = MatchSnapshot.NoWinner;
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
		MatchSnapshot snapshot = new MatchSnapshot {
			phase = phase,
			timeLeft = Mathf.Max(0f, timeLeft),
			winnerId = winnerId,
			playerIds = new ulong[playerMatchData.Count],
			kills = new int[playerMatchData.Count]
		};

		int i = 0;
		foreach (var pair in playerMatchData) {
			snapshot.playerIds[i] = pair.Key;
			snapshot.kills[i] = pair.Value.kills;
			i++;
		}
		return snapshot;
	}

	private void BroadcastState() {
		NetworkManager nm = NetworkManager.Singleton;
		MatchSnapshot snapshot = BuildSnapshot();

		// The host never receives its own message, so feed its HUD directly.
		StateChanged?.Invoke(snapshot);

		if (nm.CustomMessagingManager == null) return;

		int count = snapshot.playerIds.Length;
		using FastBufferWriter writer = new FastBufferWriter(1 + 4 + 8 + 4 + count * 12, Allocator.Temp);
		writer.WriteValueSafe((byte)snapshot.phase);
		writer.WriteValueSafe(snapshot.timeLeft);
		writer.WriteValueSafe(snapshot.winnerId);
		writer.WriteValueSafe(count);
		for (int i = 0; i < count; i++) {
			writer.WriteValueSafe(snapshot.playerIds[i]);
			writer.WriteValueSafe(snapshot.kills[i]);
		}
		nm.CustomMessagingManager.SendNamedMessageToAll(StateMessageName, writer);
	}

	private void OnStateMessage(ulong senderId, FastBufferReader reader) {
		if (NetworkManager.Singleton.IsServer) return;

		reader.ReadValueSafe(out byte phaseByte);
		reader.ReadValueSafe(out float time);
		reader.ReadValueSafe(out ulong winner);
		reader.ReadValueSafe(out int count);
		if (count < 0 || count > MaxSnapshotPlayers) return;

		MatchSnapshot snapshot = new MatchSnapshot {
			phase = (MatchPhase)phaseByte,
			timeLeft = time,
			winnerId = winner,
			playerIds = new ulong[count],
			kills = new int[count]
		};
		for (int i = 0; i < count; i++) {
			reader.ReadValueSafe(out snapshot.playerIds[i]);
			reader.ReadValueSafe(out snapshot.kills[i]);
		}

		StateChanged?.Invoke(snapshot);
	}

	// CustomMessagingManager only exists after the network has started, so register lazily.
	private void EnsureHandlerRegistered(NetworkManager nm) {
		if (nm.CustomMessagingManager == null || nm.CustomMessagingManager == registeredMessaging) return;

		nm.CustomMessagingManager.RegisterNamedMessageHandler(StateMessageName, OnStateMessage);
		registeredMessaging = nm.CustomMessagingManager;
	}

	private void UnregisterHandler() {
		if (registeredMessaging == null) return;
		if (NetworkManager.Singleton != null && NetworkManager.Singleton.CustomMessagingManager == registeredMessaging) {
			registeredMessaging.UnregisterNamedMessageHandler(StateMessageName);
		}
		registeredMessaging = null;
	}
}
