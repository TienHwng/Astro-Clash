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
        if (joinCode == "0") return; // RelayManager already reported the reason to the lobby screen.

        // The map comes from the lobby (picked by the host); fall back to this player's own choice.
        string mapScene = LobbyManager.GetLobbyMap(LobbyManager.Instance.GetJoinedLobby());
        Bots.RequestedBots = LobbyManager.GetLobbyBots(LobbyManager.Instance.GetJoinedLobby());
        MatchRules.BeginSession(LobbyManager.GetLobbyMode(LobbyManager.Instance.GetJoinedLobby()));
        MatchRules.QuickMatchSeconds = LobbyManager.GetLobbyQuickMatchSeconds(LobbyManager.Instance.GetJoinedLobby());
        Bots.Level = LobbyManager.GetLobbyBotLevel(LobbyManager.Instance.GetJoinedLobby());
        if (MapCatalog.FindByScene(mapScene) == null) mapScene = MapCatalog.Selected.sceneName;

        // Members can only join once the code is published. If publishing fails, nobody can join, so the match does not start.
        if (!await LobbyManager.Instance.SetRelayCode(joinCode))
        {
            LobbyManager.Instance.ReportStartFailure("Could not start the match. Try again.");
            NetworkManager.Singleton.Shutdown();
            return;
        }
        IsInGame = true;

        // Everyone in the lobby is coming; the match waits for their ships before the countdown (MatchManager).
        var lobby = LobbyManager.Instance.GetJoinedLobby();
        MatchManager.ExpectedHumans = lobby != null && lobby.Players != null ? lobby.Players.Count : 1;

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
