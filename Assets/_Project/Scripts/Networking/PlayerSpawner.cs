using Unity.Netcode;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Title("Player Spawner Settings")]
    [SerializeField] private GameObject playerPrefab;

    [Title("Spawn Points")]
    [SerializeField] private Transform spawnPointsRoot;

    private void Start()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            Debug.Log("PlayerSpawner: Server already started, invoking OnServerStart directly");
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
            Debug.Log($"PlayerSpawner: Spawning player for already connected client {client.ClientId}");
            TrySpawnPlayer(client.ClientId);
        }

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"PlayerSpawner: Client connected with ID {clientId}, spawning player");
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

    public void RespawnPlayer(ulong clientId)
    {
        //SpawnPlayer(clientId);
    }

    private Transform GetSpawnPoint(ulong clientId)
    {
        // Simple deterministic spawn point selection based on client ID
        int index = (int)(clientId % (ulong)spawnPointsRoot.childCount);
        return spawnPointsRoot.GetChild(index);
    }
}
