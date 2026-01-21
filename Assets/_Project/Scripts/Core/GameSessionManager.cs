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

        await LobbyManager.Instance.SetRelayCode(joinCode);
        IsInGame = true;

        NetworkManager.Singleton.SceneManager.LoadScene(SceneName.LoadingScene.ToString(), LoadSceneMode.Single);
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
