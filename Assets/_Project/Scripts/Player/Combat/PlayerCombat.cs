using Unity.Netcode;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    [Title("Combat Module")] // Odin Inspector attribute
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;

    private PlayerController player;
    private PlayerStatsSO stats;

    [ReadOnly] public NetworkVariable<int> Ammo = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private float reloadTimer;

    public void Init(PlayerController player)
    {
        this.player = player;
        this.stats = player.stats;
        if (IsServer) this.Ammo.Value = stats.maxAmmo;
        this.reloadTimer = 0f;
    }
    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        if (player != null) player.health.OnDied += Health_OnDied;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();

        if (!IsServer) return;
        if (player != null) player.health.OnDied -= Health_OnDied;
    }

    // Server-side tick
    public void Tick()
    {
        if (IsServer) HandleReload();
    }

    private void HandleReload()
    {
        if (Ammo.Value >= stats.maxAmmo) return;

        reloadTimer += Time.deltaTime;
        if (reloadTimer >= stats.reloadPerBullet)
        {
            Ammo.Value++;
            reloadTimer = 0f;
        }
    }

    private void Health_OnDied()
    {
        Debug.Log("Player died, despawning bullets");
    }

    // Server-side shoot method
    public void ServerShoot(Vector2 dir)
    {
        if (Ammo.Value <= 0) return;
        Ammo.Value--;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        bullet.GetComponent<NetworkObject>().Spawn();
        bullet.GetComponent<BulletNetwork>().InitClientRpc(dir);

        PlayerSnapshot snapshot = player.CaptureSnapshot();
        ShootClientRpc(dir, snapshot);
    }

    [ClientRpc]
    private void ShootClientRpc(Vector2 dir, PlayerSnapshot playerState)
    {
        player.SyncPlayerSnapshot(playerState);
        player.movement.ApplyRecoil(dir);
    }
}
