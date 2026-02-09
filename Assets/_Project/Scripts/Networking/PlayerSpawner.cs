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
        NetworkManager.Singleton.OnServerStarted += OnServerStart;
        Debug.Log("PlayerSpawner: Registered OnServerStarted callback");
        if (NetworkManager.Singleton.IsServer)
        {
            Debug.Log("PlayerSpawner: Server already started, invoking OnServerStart directly");
            OnServerStart();
        }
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

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            SpawnPlayer(client.ClientId);
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        SpawnPlayer(clientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        Transform spawnPoint = GetSpawnPoint(clientId);
        Debug.Log($"Spawning player for client {clientId} at {spawnPoint.position}");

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
