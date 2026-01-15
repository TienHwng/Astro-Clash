using Sirenix.OdinInspector;
using Unity.Netcode;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Title("Combat Module")] // Odin Inspector attribute
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;

    private Player player;
    private PlayerStatsSO stats;

    private int ammo;
    private float reloadTimer;

    public void Init(Player player)
    {
        this.player = player;
        this.stats = player.stats;
        this.ammo = stats.maxAmmo;
        this.reloadTimer = 0f;
    }

    // Server-side tick
    public void Tick()
    {
        HandleReload();
    }

    private void HandleReload()
    {
        if (ammo >= stats.maxAmmo) return;

        reloadTimer += Time.deltaTime;
        if (reloadTimer >= stats.reloadPerBullet)
        {
            ammo++;
            reloadTimer = 0f;
        }
    }

    // Server-side shoot method
    public void ServerShoot(Vector2 dir)
    {
        if (ammo <= 0) return;
        ammo--;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        player.movement.ApplyRecoil(dir);

        bullet.GetComponent<BulletNetwork>().Init(dir);
        bullet.GetComponent<NetworkObject>().Spawn();
    }
}
