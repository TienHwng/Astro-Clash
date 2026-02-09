using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public static PlayerSpawner Instance { get; private set; }

    [Title("Player Spawner Settings")]
    [SerializeField] private GameObject playerPrefab;

    [Title("Spawn Points")]
    [SerializeField] private Transform spawnPointsRoot;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            OnServerStart();
            return;
        }
        NetworkManager.Singleton.OnServerStarted += OnServerStart;
    }

    private void OnDestroy()
    {
        if (!NetworkManager.Singleton) return;
        if (!NetworkManager.Singleton.IsServer) return;
        NetworkManager.Singleton.OnServerStarted -= OnServerStart;
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    private void OnServerStart()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            TrySpawnPlayer(client.ClientId);
        }

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        TrySpawnPlayer(clientId);
    }

    private void TrySpawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
            return;
        if (client.PlayerObject != null)
            return;

        SpawnPlayer(clientId);
    }

    private void SpawnPlayer(ulong clientId)
    {

        Transform spawnPoint = GetSpawnPoint(clientId);

        GameObject player = Instantiate(
            playerPrefab, 
            spawnPoint.position, 
            spawnPoint.rotation
        );

        NetworkObject networkObject = player.GetComponent<NetworkObject>();
        networkObject.SpawnAsPlayerObject(clientId);
    }

    public IEnumerator RespawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) yield break;
        yield return new WaitForSeconds(3f);
        TrySpawnPlayer(clientId);
    }

    private Transform GetSpawnPoint(ulong clientId)
    {
        // Simple deterministic spawn point selection based on client ID
        int index = (int)(clientId % (ulong)spawnPointsRoot.childCount);
        return spawnPointsRoot.GetChild(index);
    }
}
