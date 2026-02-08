using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerMatchData
{
    public int kills;
    public PlayerMatchData()
    {
        kills = 0;
    }
}

public class MatchManager : NetworkBehaviour
{
    public static MatchManager Instance { get; private set; }

    [SerializeField] private MatchSettings matchSettings;

    private Dictionary<ulong, PlayerNetwork> players = new Dictionary<ulong, PlayerNetwork>();
    private Dictionary<ulong, PlayerMatchData> playerMatchData = new Dictionary<ulong, PlayerMatchData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            PlayerNetwork player = client.PlayerObject.GetComponent<PlayerNetwork>();
            RegisterPlayer(player);
        }

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        if (!IsServer) return;
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        var player = NetworkManager.Singleton
            .ConnectedClients[clientId]
            .PlayerObject
            .GetComponent<PlayerNetwork>();

        RegisterPlayer(player);
    }

    public void RegisterPlayer(PlayerNetwork player)
    {
        if (!IsSpawned)
        {
            Debug.LogWarning("MatchManager not spawned yet");
            return;
        }

        if (!IsServer) return;
        if (players.ContainsKey(player.OwnerClientId)) return;
        //Debug.Log($"Registering player {player.OwnerClientId} to MatchManager");

        players.Add(player.OwnerClientId, player);
        playerMatchData.Add(player.OwnerClientId, new PlayerMatchData());
    }

    public void OnPlayerDied(PlayerNetwork player, ulong killerId)
    {
        if (!IsServer) return;
        if (!players.ContainsKey(player.OwnerClientId)) return;

        playerMatchData[killerId].kills++;
    }

    public void StartNextRound()
    {
        if (!IsServer) return;
    }
}
