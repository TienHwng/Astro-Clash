using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

public class NetworkBootstrap : MonoBehaviour
{
    public static NetworkBootstrap Instance { get; private set; }

    private async void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            await UnityServices.InitializeAsync();

            AuthenticationService.Instance.SignedIn += () =>
            {
                Debug.Log($"Player signed in anonymously with PlayerID: {AuthenticationService.Instance.PlayerId}");
            };

            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //public async void Authenticate()
    //{
    //    InitializationOptions initializationOptions = new InitializationOptions();
    //    initializationOptions.SetProfile(PlayerProfile.Instance.PlayerName);

    //    await UnityServices.InitializeAsync(initializationOptions);

    //    AuthenticationService.Instance.SignedIn += () =>
    //    {
    //        Debug.Log($"Player signed in anonymously with PlayerID: {AuthenticationService.Instance.PlayerId}");
    //        //RefreshLobbyList();
    //    };

    //    await AuthenticationService.Instance.SignInAnonymouslyAsync();
    //}
}
