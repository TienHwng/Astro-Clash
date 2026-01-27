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
        ServerTick();
        if (!IsOwner) return;

        player.input.Tick();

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
}