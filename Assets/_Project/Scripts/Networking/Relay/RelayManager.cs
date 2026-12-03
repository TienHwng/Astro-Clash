using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

// Opens and joins the Relay side of an online match. Relay carries the traffic between phones on different networks,
// so the players do not need the same Wi-Fi or any open port. Traffic is encrypted with DTLS.
// Every failure is reported through LobbyManager.ReportStartFailure, so the player sees why the match did not start.
public class RelayManager : MonoBehaviour
{
    // Relay endpoint type. "dtls" encrypts every packet (NFR-06). Each allocation lists one endpoint per type, each on
    // its own port: the plain RelayServer field is the UDP one, so turning on secure mode with it made the host start
    // while clients never finished the handshake. ToRelayServerData picks the endpoint that matches the type.
    private const string RelayConnectionType = "dtls";

    public static RelayManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Host: asks Relay for a room with maxPlayers - 1 guest slots and starts the host. Returns the join code, or "0" on failure.
    public async Task<string> CreateRelay(int maxPlayers)
    {
        if (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsHost || maxPlayers < 1)
        {
            Debug.LogWarning("Already connected, ignoring CreateRelay");
            return "0";
        }

        try
        {
            // No region given: Relay picks the one with the best latency from the host (QoS). The log says which,
            // so the team can check ping against it (Singapore is usually the closest to Vietnam).
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
            Debug.Log($"[Relay] Room opened in region {allocation.Region}, server {allocation.RelayServer.IpV4}");

            string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(
                allocation.ToRelayServerData(RelayConnectionType));

            NetworkManager.Singleton.StartHost();

            return joinCode;
        }
        catch (Exception e)
        {
            // Catches Relay errors and also "no Internet" or "services not started", so the host never waits forever.
            Debug.LogWarning($"[Relay] Could not open the room: {e.GetType().Name}: {e.Message}");
            LobbyManager.Instance?.ReportStartFailure("Could not open an online room. Check your connection and try again.");
        }
        return "0";
    }

    // Client: joins the host's Relay room with the code the lobby published, then starts the client.
    public async void JoinRelay(string joinCode)
    {
        if (NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsHost)
        {
            Debug.LogWarning("Already connected, ignoring JoinRelay");
            return;
        }

        try
        {
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
            Debug.Log($"[Relay] Joined a room in region {joinAllocation.Region}, server {joinAllocation.RelayServer.IpV4}");

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(
                joinAllocation.ToRelayServerData(RelayConnectionType));

            NetworkManager.Singleton.StartClient();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[Relay] Could not join the host's room: {e.GetType().Name}: {e.Message}");
            LobbyManager.Instance?.ReportStartFailure("Could not join the match. The host may have closed the room.");
        }
    }
}
