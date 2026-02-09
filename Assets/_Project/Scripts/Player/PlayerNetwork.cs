using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    private PlayerController player;
    [Title("Modules")]
    [SerializeField] private Transform cameraPivot;
    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    public override void OnNetworkSpawn()
    {
        player.Init();
        if (IsOwner) CameraHandler.Instance.SetTarget(cameraPivot);
        if (IsServer)
        {
            Debug.Log($"Player {OwnerClientId} spawned and registering to MatchManager");
            //MatchManager.Instance.RegisterPlayer(this);
            player.health.OnDied += HandleDeath;
        }
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        if (IsServer)
        {
            player.health.OnDied -= HandleDeath;
        }
    }

    private void HandleDeath(ulong killerId)
    {
        if (!IsServer) return;

        //MatchManager.Instance.OnPlayerDied(this, killerId);
    }

    private void Update()
    {
        ServerTick();
        if (!IsOwner) return;

        player.input.Tick();
        player.cameraPivotHandler.Tick();

        Vector2 lookDir = (player.input.MouseWorldPos - (Vector2)transform.position).normalized;
        SendLookServerRpc(lookDir);

        if (player.input.ShootPressed) ShootServerRpc(lookDir);
        if (player.input.dashPressed)
        {
            ArcDashAbilityArgs args = new ArcDashAbilityArgs(player.input.MouseWorldPos, ArcDashDirection.CounterClockwise);
            DashStartServerRpc(args);
        }
        if (player.input.dashReleased)
        {
            DashEndServerRpc();
        }

        player.input.ClearFrameInput();
    }

    private void FixedUpdate()
    {
        player.abilities.FixedTick();
    }

    private void ServerTick()
    {
        if (!IsServer) return;
        player.movement.Tick();
        player.combat.Tick();
        player.abilities.Tick();
    }

    [ServerRpc]
    private void SendLookServerRpc(Vector2 lookDir)
    {
        player.movement.SetLookDirection(lookDir);
    }

    [ServerRpc]
    private void ShootServerRpc(Vector2 shootDir)
    {
        player.combat.ServerShoot(shootDir);
    }

    [ServerRpc]
    private void DashStartServerRpc(ArcDashAbilityArgs args)
    {
        player.abilities.arcDash.ServerTryActivate(args);
    }

    [ServerRpc]
    private void DashEndServerRpc()
    {
        player.abilities.arcDash.ServerTryDeactivate();
    }

    public void ServerSyncPlayerSnapshot()
    {
        if (!IsServer) return;

        PlayerSnapshot snapshot = player.CaptureSnapshot();
        SyncPlayerSnapshotClientRpc(snapshot);
    }

    [ClientRpc]
    private void SyncPlayerSnapshotClientRpc(PlayerSnapshot snapshot)
    {
        if (IsServer) return;
        Debug.Log($"Client syncing snapshot: Pos {snapshot.position}, Vel {snapshot.velocity}");
        player.SyncPlayerSnapshot(snapshot);
    }
}