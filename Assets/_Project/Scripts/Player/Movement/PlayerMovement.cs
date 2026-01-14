using UnityEngine;
using Utilities.Screen;

public class PlayerMovement : MonoBehaviour
{
    private Player player;
    private Rigidbody2D rb;
    private PlayerStatsSO stats;

    public void Init(Player player)
    {
        this.player = player;
        this.rb = player.rb;
        this.stats = player.stats;
    }

    public void Tick()
    {
        RotateToMouse();
    }

    private void RotateToMouse()
    {
        Vector3 direction = player.input.MouseWorldPos - rb.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;

        rb.rotation = angle;
    }

    public void ApplyRecoil(Vector3 direction)
    {
        rb.AddForce(direction * -stats.moveSpeed, ForceMode2D.Impulse);
    }
}
