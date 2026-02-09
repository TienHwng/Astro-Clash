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
    public static MatchManager Instance { get; private set; }

    //[SerializeField] private MatchSettings matchSettings;

    //private Dictionary<ulong, PlayerNetwork> players = new Dictionary<ulong, PlayerNetwork>();
    //private Dictionary<ulong, PlayerMatchData> playerMatchData = new Dictionary<ulong, PlayerMatchData>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    public void OnPlayerDied(ulong playerId, ulong killerId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        //if (!players.ContainsKey(player.OwnerClientId)) return;

        //playerMatchData[killerId].kills++;
        StartCoroutine(PlayerSpawner.Instance.RespawnPlayer(playerId));
    }
}
