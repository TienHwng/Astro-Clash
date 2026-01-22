using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    private PlayerController player;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    public override void OnNetworkSpawn()
    {
        player.Init();
    }

    private void Update()
    {
        if (!IsOwner) return;

        player.input.Tick();

        Vector2 lookDir = (player.input.MouseWorldPos - (Vector2)transform.position).normalized;

        SendLookServerRpc(lookDir);

        if (player.input.ShootPressed) 
        {
            SyncPlayerPositionServerRpc();
            ShootServerRpc(lookDir);
        }
        if (player.input.dashPressed) 
        {
            SyncPlayerPositionServerRpc();
            DashStartServerRpc(); 
        }
        if (player.input.dashReleased) 
        {
            DashEndServerRpc();
            SyncPlayerPositionServerRpc();
        }

        player.input.ClearFrameInput();
    }

    private void FixedUpdate()
    {
        if (!IsServer) return;

        player.movement.Tick();
        player.combat.Tick();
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
    private void DashStartServerRpc()
    {
        player.abilities.arcDash.ServerTryActivate();
    }

    [ServerRpc]
    private void DashEndServerRpc()
    {
        player.abilities.arcDash.Cancel();
    }

    [ServerRpc]
    private void SyncPlayerPositionServerRpc()
    {
        SyncPlayerPositionClientRpc(transform.position);
    }

    [ClientRpc]
    private void SyncPlayerPositionClientRpc(Vector3 position)
    {
        if (IsOwner) return;
        transform.position = position;
    }
}