using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour {
	public static PlayerSpawner Instance { get; private set; }

	[Title("Player Spawner Settings")]
	[SerializeField] private GameObject playerPrefab;

	[Title("Spawn Points")]
	[SerializeField] private Transform spawnPointsRoot;

	private void Awake() {
		if (Instance != null) {
			Destroy(this.gameObject);
			return;
		}
		Instance = this;
	}

	private void Start() {
		if (NetworkManager.Singleton.IsServer) {
			OnServerStart();
			return;
		}
		NetworkManager.Singleton.OnServerStarted += OnServerStart;
	}

	private void OnDestroy() {
		if (!NetworkManager.Singleton) return;
		// Unsubscribe even when the server has already shut down (leaving a match), or the next match would
		// call into this destroyed spawner.
		NetworkManager.Singleton.OnServerStarted -= OnServerStart;
		NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
	}

	private void OnServerStart() {
		Debug.Log("Server Started, spawning existing clients...");
		if (!NetworkManager.Singleton.IsServer) return;

		// Decide the arena size before anyone spawns, so every ship starts inside it.
		if (MatchManager.Instance != null) MatchManager.Instance.ServerSizeArena(true);

		foreach (var client in NetworkManager.Singleton.ConnectedClientsList) {
			TrySpawnPlayer(client.ClientId);
		}

		// AI pilots asked for in the lobby or the LAN window.
		for (int i = 0; i < Bots.RequestedBots; i++) {
			TrySpawnBot(Bots.IdFor(i));
		}

		NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
	}

	private void OnClientConnected(ulong clientId) {
		if (MatchManager.Instance != null) MatchManager.Instance.ServerSizeArena(false);
		TrySpawnPlayer(clientId);
	}

	private void TrySpawnPlayer(ulong clientId) {
		if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
			return;
		if (client.PlayerObject != null)
			return;
		// Classic sudden death: only the tied finalists fly; everyone else watches.
		if (MatchRules.Mode == MatchMode.Classic && MatchRules.IsSittingOut(clientId))
			return;

		SpawnPlayer(clientId);
	}

	private void SpawnPlayer(ulong clientId) {

		// The spawn point furthest from everyone already flying, so nobody can camp a fixed spawn.
		Transform spawnPoint = GetFarthestSpawnPoint();

		// Exactly on the landing pad, which moves in with the fences in a small match.
		GameObject player = Instantiate(
			playerPrefab,
			ArenaBounds.SpawnPositionFor(spawnPoint.position),
			spawnPoint.rotation
		);

		NetworkObject networkObject = player.GetComponent<NetworkObject>();
		networkObject.SpawnAsPlayerObject(clientId);
	}

	public IEnumerator RespawnPlayer(ulong clientId) {
		if (!NetworkManager.Singleton.IsServer) yield break;
		yield return new WaitForSeconds(3f);
		if (MatchManager.Instance != null && !MatchManager.Instance.IsPlaying) yield break;
		EnsurePlayerSpawned(clientId);
	}

	public void EnsurePlayerSpawned(ulong clientId) {
		if (!NetworkManager.Singleton.IsServer) return;
		if (Bots.IsBot(clientId)) TrySpawnBot(clientId);
		else TrySpawnPlayer(clientId);
	}

	// Bots are ordinary ships owned by the host; ShipNetwork hands them to a BotBrain once spawned.
	private void TrySpawnBot(ulong botId) {
		if (MatchRules.Mode == MatchMode.Classic && MatchRules.IsSittingOut(botId)) return;
		if (MatchManager.Instance != null) {
			ShipNetwork existing = MatchManager.Instance.GetPlayer(botId);
			if (existing != null && existing.IsSpawned) return;
		}

		Transform spawnPoint = GetFarthestSpawnPoint();
		GameObject bot = Instantiate(playerPrefab, ArenaBounds.SpawnPositionFor(spawnPoint.position), spawnPoint.rotation);
		bot.name = Bots.DisplayName(botId);

		int skin = ShipSkins.Count > 0 ? (int)((botId - Bots.BotIdBase + 1) % (ulong)ShipSkins.Count) : 0;
		bot.GetComponent<ShipNetwork>().ConfigureBot(botId, skin);
		bot.GetComponent<NetworkObject>().Spawn(true);
	}

	// The spawn point furthest from every ship still flying, so new ships do not appear on top of anyone.
	private Transform GetFarthestSpawnPoint() {
		Transform best = spawnPointsRoot.GetChild(0);
		float bestDistance = -1f;
		ShipNetwork[] ships = FindObjectsByType<ShipNetwork>(FindObjectsSortMode.None);

		foreach (Transform point in spawnPointsRoot) {
			float nearest = float.MaxValue;
			foreach (ShipNetwork ship in ships) {
				if (!ship.IsSpawned) continue;
				nearest = Mathf.Min(nearest, Vector2.Distance(ArenaBounds.SpawnPositionFor(point.position), ship.transform.position));
			}
			if (nearest > bestDistance) {
				bestDistance = nearest;
				best = point;
			}
		}
		return best;
	}
}
