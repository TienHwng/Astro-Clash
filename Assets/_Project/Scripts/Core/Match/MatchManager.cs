using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerMatchData {
	public int kills;
	public PlayerMatchData() {
		kills = 0;
	}
}

public class MatchManager : MonoBehaviour {
	public static MatchManager Instance { get; private set; }

	private int playerCount = 0;
	private Dictionary<ulong, ShipNetwork> players = new Dictionary<ulong, ShipNetwork>();
	private Dictionary<ulong, PlayerMatchData> playerMatchData = new Dictionary<ulong, PlayerMatchData>();

	public int PlayerCount => playerCount;

	private void Awake() {
		if (Instance != null) {
			Destroy(this.gameObject);
			return;
		}
		Instance = this;
	}

	public void RegisterPlayer(ulong playerId, ShipNetwork player) {
		if (!NetworkManager.Singleton.IsServer) return;
		if (players.ContainsKey(playerId)) return;

		players.Add(playerId, player);
		playerMatchData.Add(playerId, new PlayerMatchData());
		playerCount++;

		Debug.Log($"Registered player {playerId}");
	}

	public void OnPlayerDied(ulong playerId, ulong killerId) {
		if (!NetworkManager.Singleton.IsServer) return;
		if (!players.ContainsKey(playerId)) return;
		if (!players.ContainsKey(killerId)) return;

		playerMatchData[killerId].kills++;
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
}
