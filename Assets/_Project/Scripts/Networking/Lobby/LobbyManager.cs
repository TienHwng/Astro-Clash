using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using System.Collections.Generic;
using System;
using NUnit.Framework;
using System.Threading.Tasks;
using Unity.VisualScripting;
using Unity.Netcode;

public class LobbyManager : MonoBehaviour
{
    public static LobbyManager Instance { get; private set; }

    public const string KEY_PLAYER_NAME = "PlayerName";
    public const string KEY_STARTED_GAME = "StartedGame";
    public const int MAX_PLAYERS = 8;

    public event EventHandler OnLeftLobby;
    public event EventHandler OnGameStarted;
    public event EventHandler<LobbyEventArgs> OnJoinedLobby;
    public event EventHandler<LobbyEventArgs> OnJoinedLobbyUpdate;
    public event EventHandler<LobbyEventArgs> OnKickedFromLobby;
    public event EventHandler<LobbyListEventArgs> OnLobbyListChanged;

    public class LobbyEventArgs : EventArgs
    {
        public Lobby lobby;
    }

    public class LobbyListEventArgs : EventArgs
    {
        public List<Lobby> lobbyList;
    }

    private Lobby hostLobby;
    private Lobby joinedLobby;
    private float heartbeatTimer;
    private float lobbyPollTimer;
    private float refreshLobbyListTimer;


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
        HandleLobbyHeartbeat();
        HandleLobbyPolling();
        HandleLobbyListRefresh();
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

                Debug.Log("Sending lobby heartbeat ping...");

                await LobbyService.Instance.SendHeartbeatPingAsync(hostLobby.Id);
            }
        }
    }

    private async void HandleLobbyPolling()
    {
        if (joinedLobby != null)
        {
            lobbyPollTimer -= Time.deltaTime;
            if (lobbyPollTimer <= 0f)
            {
                float lobbyPollInterval = 1.1f;
                lobbyPollTimer = lobbyPollInterval;

                joinedLobby = await LobbyService.Instance.GetLobbyAsync(joinedLobby.Id);

                OnJoinedLobbyUpdate?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });

                hostLobby = joinedLobby.HostId == AuthenticationService.Instance.PlayerId ? joinedLobby : null;

                if (!IsPlayerInLobby())
                {
                    // Player has been kicked from the lobby
                    OnKickedFromLobby?.Invoke(this, new LobbyEventArgs { lobby = joinedLobby });
                    hostLobby = null;
                    joinedLobby = null;
                }

                if (joinedLobby.Data.ContainsKey(KEY_STARTED_GAME) && joinedLobby.Data[KEY_STARTED_GAME].Value != "0")
                {
                    // Game has started
                    if (!IsHost()) RelayManager.Instance.JoinRelay(joinedLobby.Data[KEY_STARTED_GAME].Value);

                    joinedLobby = null;

                    OnGameStarted?.Invoke(this, EventArgs.Empty);
                }
            }
        }
    }

    private void HandleLobbyListRefresh()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized) return;
        if (!AuthenticationService.Instance.IsSignedIn) return;

        refreshLobbyListTimer -= Time.deltaTime;
        if (refreshLobbyListTimer <= 0)
        {
            float refreshInterval = 5f;
            refreshLobbyListTimer = refreshInterval;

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
                    { KEY_STARTED_GAME, new DataObject(DataObject.VisibilityOptions.Member, "0") }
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
            Debug.LogError($"Failed to create lobby: {e}");
        }
    }

    public async void RefreshLobbyList()
    {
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
            Debug.LogError(e);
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
            Debug.LogError($"Failed to join lobby: {e}");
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
            Debug.LogError($"Failed to join lobby: {e}");
        }
    }

    public async void LeaveLobby()
    {
        if (joinedLobby == null) return;

        try
        {
            await LobbyService.Instance.RemovePlayerAsync(joinedLobby.Id, AuthenticationService.Instance.PlayerId);
            hostLobby = null;
            joinedLobby = null;

            OnLeftLobby?.Invoke(this, EventArgs.Empty);
        }
        catch (LobbyServiceException e)
        {
            Debug.LogError(e);
        }
    }

    public async void KickPlayer(Player player)
    {
        try
        {
            Debug.Log($"Kicking player {player.Data[KEY_PLAYER_NAME].Value} from lobby...");
            await LobbyService.Instance.RemovePlayerAsync(hostLobby.Id, player.Id);
        }
        catch (LobbyServiceException e)
        {
            Debug.LogError(e);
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
            Debug.LogError(e);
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
            Debug.LogError(e);
        }
    }

    //public async void StartGame()
    //{
    //    if (hostLobby == null || !IsHost()) return;
    //    try
    //    {
    //        string joinCode = await RelayManager.Instance.CreateRelay();

    //        await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
    //        {
    //            Data = new Dictionary<string, DataObject>
    //            {
    //                { KEY_STARTED_GAME, new DataObject(DataObject.VisibilityOptions.Member, joinCode) }
    //            }
    //        });
    //    }
    //    catch (LobbyServiceException e)
    //    {
    //        Debug.LogError(e);
    //    }
    //}

    public async Task SetRelayCode(string joinCode)
    {
        if (hostLobby == null || !IsHost()) return;
        try
        {
            await LobbyService.Instance.UpdateLobbyAsync(hostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    { KEY_STARTED_GAME, new DataObject(DataObject.VisibilityOptions.Member, joinCode) }
                }
            });
        }
        catch (LobbyServiceException e)
        {
            Debug.LogError(e);
        }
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
            Debug.LogError(ex);
        }
    }
}
