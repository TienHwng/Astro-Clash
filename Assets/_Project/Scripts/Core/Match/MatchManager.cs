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

public class MatchManager : MonoBehaviour
{
    //public static MatchManager Instance { get; private set; }

    //[SerializeField] private MatchSettings matchSettings;

    //private Dictionary<ulong, PlayerNetwork> players = new Dictionary<ulong, PlayerNetwork>();
    //private Dictionary<ulong, PlayerMatchData> playerMatchData = new Dictionary<ulong, PlayerMatchData>();

    //private void Awake()
    //{
    //    if (Instance != null)
    //    {
    //        Destroy(this.gameObject);
    //        return;
    //    }
    //    Instance = this;
    //}

    //private void Start()
    //{
    //    if (!NetworkManager.Singleton.IsServer) return;

    //    NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    //    NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

    //    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    //    {
    //        PlayerNetwork player = client.PlayerObject.GetComponent<PlayerNetwork>();
    //        RegisterPlayer(player);
    //    }
    //}

    //private void OnDestroy()
    //{
    //    if (!NetworkManager.Singleton) return;
    //    if (!NetworkManager.Singleton.IsServer) return;
    //    NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    //    NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
    //}

    //private void OnClientConnected(ulong clientId)
    //{
    //    var player = NetworkManager.Singleton
    //        .ConnectedClients[clientId]
    //        .PlayerObject
    //        .GetComponent<PlayerNetwork>();

    //    RegisterPlayer(player);
    //}

    //private void OnClientDisconnected(ulong clientId)
    //{
    //    if (!players.ContainsKey(clientId)) return;
    //    players.Remove(clientId);
    //    playerMatchData.Remove(clientId);
    //}

    //public void RegisterPlayer(PlayerNetwork player)
    //{
    //    if (!NetworkManager.Singleton.IsServer) return;
        
    //    ulong clientId = player.OwnerClientId;
    //    if (players.ContainsKey(clientId)) return;

    //    players.Add(player.OwnerClientId, player);
    //    playerMatchData.Add(player.OwnerClientId, new PlayerMatchData());
    //}

    //public void OnPlayerDied(PlayerNetwork player, ulong killerId)
    //{
    //    if (!NetworkManager.Singleton.IsServer) return;
    //    if (!players.ContainsKey(player.OwnerClientId)) return;

    //    playerMatchData[killerId].kills++;
    //}

    //public void StartNextRound()
    //{
    //    if (!NetworkManager.Singleton.IsServer) return;
    //}
}
