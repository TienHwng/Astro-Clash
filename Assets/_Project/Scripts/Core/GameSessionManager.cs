using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSessionManager : MonoBehaviour
{
    public static GameSessionManager Instance { get; private set; }

    public bool IsInGame { get; private set; }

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

    public async void HostStartGame()
    {
        if (IsInGame) return;
        if (!LobbyManager.Instance || !LobbyManager.Instance.IsHost()) return;

        string joinCode = await RelayManager.Instance.CreateRelay(LobbyManager.MAX_PLAYERS);
        if (joinCode == "0") return;

        // The map comes from the lobby (picked by the host); fall back to this player's own choice.
        string mapScene = LobbyManager.GetLobbyMap(LobbyManager.Instance.GetJoinedLobby());
        Bots.RequestedBots = LobbyManager.GetLobbyBots(LobbyManager.Instance.GetJoinedLobby());
        MatchRules.BeginSession(LobbyManager.GetLobbyMode(LobbyManager.Instance.GetJoinedLobby()));
        MatchRules.QuickMatchSeconds = LobbyManager.GetLobbyQuickMatchSeconds(LobbyManager.Instance.GetJoinedLobby());
        Bots.Level = LobbyManager.GetLobbyBotLevel(LobbyManager.Instance.GetJoinedLobby());
        if (MapCatalog.FindByScene(mapScene) == null) mapScene = MapCatalog.Selected.sceneName;

        await LobbyManager.Instance.SetRelayCode(joinCode);
        IsInGame = true;

        NetworkManager.Singleton.SceneManager.LoadScene(mapScene, LoadSceneMode.Single);
    }

    public void HostStopGame()
    {
        IsInGame = false;
    }

    public void QuitGame()
    {
        IsInGame = false;
    }
}
