using System;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;

// Starts Unity Services and signs the player in anonymously, which online play (Lobby, Relay) needs.
// A failure (no Internet, project not linked to Unity Cloud, service down) used to be lost inside an async method,
// so the lobby said "Connecting to online services..." for ever. Now it is caught, its reason is logged, and the
// lobby can show an offline state and try again (State, FailReason, Retry).
public class NetworkBootstrap : MonoBehaviour
{
    public enum OnlineState { Connecting, Ready, Failed }

    public static NetworkBootstrap Instance { get; private set; }
    public static OnlineState State { get; private set; } = OnlineState.Connecting;
    public static string FailReason { get; private set; }

    private bool signedInHooked;

    // The editor keeps static values between Play sessions in this project (domain reload is off).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        State = OnlineState.Connecting;
        FailReason = null;
    }

    private async void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            await Connect();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // The lobby's RETRY button: only does something after a failure.
    public static async void Retry()
    {
        if (Instance == null || State != OnlineState.Failed) return;
        await Instance.Connect();
    }

    private async Task Connect()
    {
        State = OnlineState.Connecting;
        FailReason = null;
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();

            if (!signedInHooked)
            {
                signedInHooked = true;
                AuthenticationService.Instance.SignedIn += () =>
                {
                    // NFR-06: the player ID is personal data, so release builds do not write it to the device log.
                    if (Debug.isDebugBuild) Debug.Log($"Player signed in anonymously with PlayerID: {AuthenticationService.Instance.PlayerId}");
                    else Debug.Log("Player signed in anonymously.");
                };
            }

            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
            State = OnlineState.Ready;
        }
        catch (Exception e)
        {
            State = OnlineState.Failed;
            FailReason = e.Message;
            // Shows in the Console and in logcat, so the team can see why online play is unavailable.
            Debug.LogWarning($"[Online] Unity Services unavailable: {e.GetType().Name}: {e.Message}");
        }
    }
}
