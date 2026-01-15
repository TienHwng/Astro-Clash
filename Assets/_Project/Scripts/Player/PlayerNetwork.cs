using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    public override void OnNetworkSpawn()
    {
        //if (!IsOwner)
        //{
        //    player.input.enabled = false;
        //    Debug.Log("PlayerNetwork: Disabled input for id " + OwnerClientId);
        //}
    }

    private void Update()
    {
        if (!IsOwner) return;

        player.input.Tick();

        Vector2 lookDir = (player.input.MouseWorldPos - (Vector2)transform.position).normalized;

        SendLookServerRpc(lookDir);

        if (player.input.ShootPressed) ShootServerRpc(lookDir);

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
}
