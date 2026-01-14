using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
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

    public void Tick()
    {
        HandleReload();

        if (player.input.IsFirePressed())
            TryFire();
    }

    private void HandleReload()
    {
        if (ammo < stats.maxAmmo)
        {
            reloadTimer += Time.deltaTime;
            if (reloadTimer >= stats.reloadPerBullet)
            {
                ammo++;
                reloadTimer = 0f;
            }
        }
        else
        {
            reloadTimer = 0f;
        }
    }

    private void TryFire()
    {
        if (ammo <= 0) return;
        ammo--;

        Vector3 direction = (player.input.MouseWorldPos - (Vector2)player.transform.position).normalized;
        player.movement.ApplyRecoil(direction);
    }
}
