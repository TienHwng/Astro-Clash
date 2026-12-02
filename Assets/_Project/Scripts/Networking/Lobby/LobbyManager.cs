using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

public class LobbyManager : MonoBehaviour
{
    public static LobbyManager Instance { get; private set; }

    public const string KEY_PLAYER_NAME = "PlayerName";
    public const string KEY_STARTED_GAME = "StartedGame";
    public const string KEY_MAP = "Map";
    public const string KEY_BOTS = "Bots";
    public const string KEY_MODE = "Mode";
    public const string KEY_BOT_LEVEL = "BotLevel";
    public const string KEY_TIME = "Time";
    public const int MAX_PLAYERS = 8;

    private const float LobbyListRefreshInterval = 5f;
    private const float LobbyListRetryInterval = 15f;

    public event EventHandler OnLeftLobby;
    public event EventHandler OnGameStarted;
    public event EventHandler<LobbyEventArgs> OnJoinedLobby;
    public event EventHandler<LobbyEventArgs> OnJoinedLobbyUpdate;
    public event EventHandler<LobbyEventArgs> OnKickedFromLobby;
    public event EventHandler<LobbyListEventArgs> OnLobbyListChanged;

    // A short, player-facing message when a lobby call fails (the details go to the log as a warning).
    public event Action<string> OnLobbyMessage;

    public class LobbyEventArgs : EventArgs
    {
        public Lobby lobby;
    }

    public class LobbyListEventArgs : EventArgs
    {
        public List<Lobby> lobbyList;
    }

    // The lobby list is only polled while a lobby browser is on screen, so game scenes do not keep calling the service.
    public bool AutoRefreshLobbyList { get; set; }

    public static bool ServicesReady =>
        UnityServices.State == ServicesInitializationState.Initialized && AuthenticationService.Instance.IsSignedIn;

    private Lobby hostLobby;
    private Lobby joinedLobby;
    private float heartbeatTimer;
    private float lobbyPollTimer;
    private float refreshLobbyListTimer;
    private bool pollInFlight;
    private bool staleMembershipChecked;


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

    private void Start()
    {
        PlayerProfile.Instance.OnPlayerNameChanged += PlayerProfile_OnPlayerNameChanged;
    }

    private void Update()
    {
        HandleStaleMembership();
        HandleLobbyHeartbeat();
        HandleLobbyPolling();
        HandleLobbyListRefresh();
    }

    // Logs the details as a warning (the development console only pops up for errors) and tells the UI.
    private void Report(string message, Exception exception)
    {
        string reason = exception is LobbyServiceException lobbyException ? $" ({lobbyException.Reason})" : string.Empty;
        Debug.LogWarning($"[Lobby] {message}{reason}: {exception.Message}");
        OnLobbyMessage?.Invoke(message);
    }

    // A player id that was left inside a lobby (for example when the app was closed) makes the next create or join fail
    // with a conflict, so leave any such lobby once after signing in.
    private async void HandleStaleMembership()
    {
        if (staleMembershipChecked || !ServicesReady) return;
        staleMembershipChecked = true;

        try
        {
            List<string> lobbyIds = await LobbyService.Instance.GetJoinedLobbiesAsync();
            foreach (string lobbyId in lobbyIds)
            {
                if (joinedLobby != null && joinedLobby.Id == lobbyId) continue;

                try
                {
                    await LobbyService.Instance.RemovePlayerAsync(lobbyId, AuthenticationService.Instance.PlayerId);
                    Debug.Log($"[Lobby] Left old lobby {lobbyId}");
                }
                catch (LobbyServiceException e)
                {
                    Debug.LogWarning($"[Lobby] Could not leave old lobby {lobbyId}: {e.Message}");
                }
            }
        }
        catch (LobbyServiceException e)
        {
            Debug.LogWarning($"[Lobby] Could not check for old lobbies: {e.Message}");
        }
    }

    private async void HandleLobbyHeartbeat()
    {
        if (hostLobby != null)
        {
            heartbeatTimer -= Time.deltaTime;

            if (heartbeatTimer <= 0f)
            {
                float heartbeatInterval = 15f;
                heartbeatTimer = heartbeatInterval;

                try
                {
                    await LobbyService.Instance.SendHeartbeatPingAsync(hostLobby.Id);
                }
                catch (LobbyServiceException e)
                {
                    Debug.LogWarning($"[Lobby] Heartbeat failed: {e.Message}");
                }
            }
        }
    }

    private async void HandleLobbyPolling()
    {
        if (joinedLobby == null || pollInFlight) return;

        lobbyPollTimer -= Time.deltaTime;
        if (lobbyPollTimer > 0f) return;

        float lobbyPollInterval = 1.1f;
        lobbyPollTimer = lobbyPollInterval;

        string lobbyId = joinedLobby.Id;
        Lobby updated;
        pollInFlight = true;
        try
        {
            updated = await LobbyService.Instance.GetLobbyAsync(lobbyId);
        }
        catch (LobbyServiceException e)
        {
            pollInFlight = false;
            if (e.Reason == LobbyExceptionReason.LobbyNotFound || e.Reason == LobbyExceptionReason.Forbidden)
            {
                // The lobby was closed or we were removed from it.
                Lobby lost = joinedLobby;
                hostLobby = null;
                joinedLobby = null;
                Report("The lobby is no longer available.", e);
                OnKickedFromLobby?.Invoke(this, new LobbyEventArgs { lobby = lost });
            }
            else
            {
                Debug.LogWarning($"[Lobby] Could not update the lobby: {e.Message}");
            }
            return;
        }
        pollInFlight = false;

        // We may have left (or joined another lobby) while waiting for the answer.
        if (joinedLobby == null || joinedLobby.Id != lobbyId) return;

        joinedLobby = updated;
        OnJoinedLobbyUpdate?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });

        hostLobby = joinedLobby.HostId == AuthenticationService.Instance.PlayerId ? joinedLobby : null;

        if (!IsPlayerInLobby())
        {
            // Player has been kicked from the lobby
            OnKickedFromLobby?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
            hostLobby = null;
            joinedLobby = null;
            return;
        }

        if (joinedLobby.Data != null && joinedLobby.Data.ContainsKey(KEY_STARTED_GAME) && joinedLobby.Data[KEY_STARTED_GAME].Value != "0")
        {
            // Game has started
            if (!IsHost()) RelayManager.Instance.JoinRelay(joinedLobby.Data[KEY_STARTED_GAME].Value);

            joinedLobby = null;

            OnGameStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void HandleLobbyListRefresh()
    {
        if (!AutoRefreshLobbyList || joinedLobby != null) return;
        if (!ServicesReady) return;

        refreshLobbyListTimer -= Time.deltaTime;
        if (refreshLobbyListTimer <= 0)
        {
            refreshLobbyListTimer = LobbyListRefreshInterval;

            RefreshLobbyList();
        }
    }

    public Lobby GetJoinedLobby()
    {
        return joinedLobby;
    }

    public bool IsHost()
    {
        return joinedLobby != null && joinedLobby.HostId == AuthenticationService.Instance.PlayerId;
    }

    private bool IsPlayerInLobby()
    {
        if (joinedLobby == null) return false;
        if (joinedLobby.Players == null) return false;

        foreach (Player player in joinedLobby.Players)
        {
            if (player.Id == AuthenticationService.Instance.PlayerId)
            {
                return true;
            }
        }

        return false;
    }

    // The map scene the lobby's host picked, or null when the lobby does not say.
    public static string GetLobbyMap(Lobby lobby)
    {
        if (lobby == null || lobby.Data == null) return null;
        return lobby.Data.TryGetValue(KEY_MAP, out DataObject map) ? map.Value : null;
    }

    public async void CreateLobby(string lobbyName = "MyLobby", bool isPrivate = false, int maxPlayers = 8)
    {
        if (lobbyName == null) lobbyName = "MyLobby";
        if (maxPlayers <= 0 || maxPlayers > MAX_PLAYERS) maxPlayers = MAX_PLAYERS;

        try
        {
            CreateLobbyOptions createLobbyOptions = new CreateLobbyOptions
            {
                Player = GetPlayer(),
                IsPrivate = isPrivate,
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_STARTED_GAME, new DataObject(DataObject.VisibilityOptions.Member, "0") },
                    { KEY_MAP, new DataObject(DataObject.VisibilityOptions.Public, MapCatalog.Selected.sceneName) },
                    { KEY_BOTS, new DataObject(DataObject.VisibilityOptions.Public, "0") },
                    { KEY_MODE, new DataObject(DataObject.VisibilityOptions.Public, ((int)MatchRules.SavedMode).ToString()) },
                    { KEY_BOT_LEVEL, new DataObject(DataObject.VisibilityOptions.Public, ((int)Bots.SavedLevel).ToString()) },
                    { KEY_TIME, new DataObject(DataObject.VisibilityOptions.Public, MatchRules.SavedQuickMatchSeconds.ToString()) }
                }
            };

            Lobby lobby = await LobbyService.Instance.CreateLobbyAsync(lobbyName, maxPlayers, createLobbyOptions);

            hostLobby = lobby;
            joinedLobby = lobby;
            OnJoinedLobby?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
            Debug.Log($"Lobby created with code: {lobby.LobbyCode}");
        }
        catch (LobbyServiceException e)
        {
            Report("Could not create the lobby.", e);
        }
    }

    public static BotLevel GetLobbyBotLevel(Lobby lobby)
    {
        int value = GetLobbyInt(lobby, KEY_BOT_LEVEL, (int)BotLevel.Normal);
        return (BotLevel)Mathf.Clamp(value, 0, 2);
    }

    public static int GetLobbyQuickMatchSeconds(Lobby lobby)
    {
        return MatchRules.ClampTime(GetLobbyInt(lobby, KEY_TIME, 120));
    }

    private static int GetLobbyInt(Lobby lobby, string key, int fallback)
    {
        if (lobby == null || lobby.Data == null || !lobby.Data.TryGetValue(key, out DataObject data)) return fallback;
        return int.TryParse(data.Value, out int value) ? value : fallback;
    }

    // Host only: bot level shown to everyone and used when the match starts.
    public void SetLobbyBotLevel(BotLevel level)
    {
        Bots.SavedLevel = level;
        SetLobbyValue(KEY_BOT_LEVEL, ((int)level).ToString(), "Could not change the bot level.");
    }

    // Host only: Quick Match length (30 to 120 seconds).
    public void SetLobbyQuickMatchSeconds(int seconds)
    {
        MatchRules.SavedQuickMatchSeconds = seconds;
        SetLobbyValue(KEY_TIME, MatchRules.ClampTime(seconds).ToString(), "Could not change the match time.");
    }

    private async void SetLobbyValue(string key, string value, string failMessage)
    {
        if (hostLobby == null || !IsHost()) return;

        try
        {
            hostLobby = await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    { key, new DataObject(DataObject.VisibilityOptions.Public, value) }
                }
            });
            joinedLobby = hostLobby;
            OnJoinedLobbyUpdate?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            Report(failMessage, e);
        }
    }

    public static MatchMode GetLobbyMode(Lobby lobby)
    {
        if (lobby == null || lobby.Data == null || !lobby.Data.TryGetValue(KEY_MODE, out DataObject mode)) return MatchMode.QuickMatch;
        return mode.Value == "1" ? MatchMode.Classic : MatchMode.QuickMatch;
    }

    // Host only: switch the lobby between Quick Match and Classic.
    public async void SetLobbyMode(MatchMode mode)
    {
        if (hostLobby == null || !IsHost()) return;

        MatchRules.SavedMode = mode;
        try
        {
            hostLobby = await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_MODE, new DataObject(DataObject.VisibilityOptions.Public, ((int)mode).ToString()) }
                }
            });
            joinedLobby = hostLobby;
            OnJoinedLobbyUpdate?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            Report("Could not change the mode.", e);
        }
    }

    // How many AI pilots the host added to the lobby.
    public static int GetLobbyBots(Lobby lobby)
    {
        if (lobby == null || lobby.Data == null || !lobby.Data.TryGetValue(KEY_BOTS, out DataObject bots)) return 0;
        return int.TryParse(bots.Value, out int count) ? Mathf.Clamp(count, 0, Bots.MaxBots) : 0;
    }

    // Host only: set how many bots join the match. Bots fill free seats, so players plus bots stay within the lobby size.
    public async void SetLobbyBots(int count)
    {
        if (hostLobby == null || !IsHost()) return;

        count = Mathf.Clamp(count, 0, Mathf.Min(Bots.MaxBots, hostLobby.MaxPlayers - hostLobby.Players.Count));
        try
        {
            hostLobby = await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_BOTS, new DataObject(DataObject.VisibilityOptions.Public, count.ToString()) }
                }
            });
            joinedLobby = hostLobby;
            OnJoinedLobbyUpdate?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            Report("Could not change the bots.", e);
        }
    }

    // Host only: change the map shown to everyone in the lobby and used when the game starts.
    public async void SetLobbyMap(string sceneName)
    {
        if (hostLobby == null || !IsHost()) return;

        try
        {
            hostLobby = await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_MAP, new DataObject(DataObject.VisibilityOptions.Public, sceneName) }
                }
            });
            joinedLobby = hostLobby;
            OnJoinedLobbyUpdate?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            Report("Could not change the map.", e);
        }
    }

    public async void RefreshLobbyList()
    {
        if (!ServicesReady) return;

        try
        {
            QueryLobbiesOptions queryLobbiesOptions = new QueryLobbiesOptions
            {
                Count = 25,
                Filters = new List<QueryFilter>
                {
                    new QueryFilter(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT)
                },
                Order = new List<QueryOrder>
                {
                    new QueryOrder(false, QueryOrder.FieldOptions.Created)
                }
            };

            QueryResponse queryResponse = await LobbyService.Instance.QueryLobbiesAsync(queryLobbiesOptions);

            OnLobbyListChanged?.Invoke(this, new LobbyListEventArgs { lobbyList = queryResponse.Results });
        }
        catch (LobbyServiceException e)
        {
            // Wait longer before the next automatic try so a broken connection does not flood the log.
            refreshLobbyListTimer = LobbyListRetryInterval;
            Report("Could not load the lobby list.", e);
        }
    }

    // QUICK JOIN: join any public lobby with a free slot, or open a new public one when none is free.
    // (Named Quick Join so it is not confused with the Quick Match mode.)
    public async void QuickJoin(string newLobbyName)
    {
        if (!ServicesReady)
        {
            OnLobbyMessage?.Invoke("Still connecting to online services. Try again in a moment.");
            return;
        }

        try
        {
            QuickJoinLobbyOptions options = new QuickJoinLobbyOptions
            {
                Player = GetPlayer(),
                Filter = new List<QueryFilter>
                {
                    new QueryFilter(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT)
                }
            };
            joinedLobby = await LobbyService.Instance.QuickJoinLobbyAsync(options);
            OnJoinedLobby?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            // Nobody is waiting: start a room that the next quick join will find.
            Debug.Log($"Quick join found no lobby ({e.Reason}), creating one.");
            CreateLobby(newLobbyName, false, 4);
        }
    }

    public async void JoinLobbyByCode(string lobbyCode)
    {
        try
        {
            JoinLobbyByCodeOptions joinLobbyByCodeOptions = new JoinLobbyByCodeOptions
            {
                Player = GetPlayer()
            };

            joinedLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(lobbyCode, joinLobbyByCodeOptions);

            OnJoinedLobby?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            Report("Could not join with that code.", e);
        }
    }

    public async void JoinLobby(Lobby lobby)
    {
        try
        {
            JoinLobbyByIdOptions joinLobbyByIdOptions = new JoinLobbyByIdOptions
            {
                Player = GetPlayer()
            };

            joinedLobby = await LobbyService.Instance.JoinLobbyByIdAsync(lobby.Id, joinLobbyByIdOptions);

            OnJoinedLobby?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
        }
        catch (LobbyServiceException e)
        {
            Report("Could not join that lobby.", e);
        }
    }

    public async void LeaveLobby()
    {
        if (joinedLobby == null) return;

        string lobbyId = joinedLobby.Id;
        hostLobby = null;
        joinedLobby = null;

        try
        {
            await LobbyService.Instance.RemovePlayerAsync(lobbyId, AuthenticationService.Instance.PlayerId);
        }
        catch (LobbyServiceException e)
        {
            Debug.LogWarning($"[Lobby] Could not leave the lobby cleanly: {e.Message}");
        }

        // Leave locally even if the service call failed, so the UI never gets stuck in a lobby.
        OnLeftLobby?.Invoke(this, EventArgs.Empty);
    }

    public async void KickPlayer(Player player)
    {
        if (hostLobby == null) return;

        try
        {
            Debug.Log($"Kicking player {player.Data[KEY_PLAYER_NAME].Value} from lobby...");
            await LobbyService.Instance.RemovePlayerAsync(hostLobby.Id, player.Id);
        }
        catch (LobbyServiceException e)
        {
            Report("Could not remove that player.", e);
        }
    }

    public async void MigrateLobbyHost(string newHostPlayerId)
    {
        if (hostLobby == null) return;

        try
        {
            await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                HostId = newHostPlayerId
            });
            joinedLobby = hostLobby;
            hostLobby = null;
        }
        catch (LobbyServiceException e)
        {
            Report("Could not hand over the lobby.", e);
        }
    }

    public void MigrateLobbyHost()
    {
        MigrateLobbyHost(joinedLobby.Players[1].Id);
    }

    public async void DeleteLobby()
    {
        if (hostLobby == null) return;

        try
        {
            await LobbyService.Instance.DeleteLobbyAsync(hostLobby.Id);
            hostLobby = null;
            joinedLobby = null;
        }
        catch (LobbyServiceException e)
        {
            Report("Could not close the lobby.", e);
        }
    }

    // Host only: publish the Relay join code to the members and lock the lobby, so Quick Join and code search no
    // longer offer a room whose match has started. Returns false when the code could not be published; the match must then not start.
    public async Task<bool> SetRelayCode(string joinCode)
    {
        if (hostLobby == null || !IsHost()) return false;
        try
        {
            hostLobby = await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                IsLocked = true,
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_STARTED_GAME, new DataObject(DataObject.VisibilityOptions.Member, joinCode) }
                }
            });
            return true;
        }
        catch (LobbyServiceException e)
        {
            Report("Could not tell the lobby that the game started.", e);
            return false;
        }
    }

    // Shown to the player when a start (host Relay or client join) fails. Listeners hide the launch screen.
    public event Action<string> OnStartFailed;

    public void ReportStartFailure(string message)
    {
        Debug.LogWarning($"[Lobby] Start failed: {message}");
        OnStartFailed?.Invoke(message);
    }

    private void PrintPlayers(Lobby lobby)
    {
        Debug.Log($"Players in lobby {lobby.Name}:");
        foreach (Player player in lobby.Players)
        {
            Debug.Log($"- {player.Data["PlayerName"].Value}");
        }
    }

    private Player GetPlayer()
    {
        return new Player
        {
            Data = new Dictionary<string, PlayerDataObject>
            {
                { KEY_PLAYER_NAME, new PlayerDataObject(PlayerDataObject.VisibilityOptions.Public, PlayerProfile.Instance.PlayerName) }
            }
        };
    }

    private async void PlayerProfile_OnPlayerNameChanged(object sender, System.EventArgs e)
    {
        if (joinedLobby == null) return;

        try
        {
            await LobbyService.Instance.UpdatePlayerAsync(
                joinedLobby.Id,
                AuthenticationService.Instance.PlayerId,
                new UpdatePlayerOptions
                {
                    Data = new Dictionary<string, PlayerDataObject>
                    {
                        { "PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Public, PlayerProfile.Instance.PlayerName) }
                    }
                }
            );
        }
        catch (LobbyServiceException ex)
        {
            Report("Could not update your name in the lobby.", ex);
        }
    }
}
