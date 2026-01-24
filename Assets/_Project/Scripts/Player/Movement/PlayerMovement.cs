using UnityEngine;
using Utilities.Screen;

public class PlayerMovement : MonoBehaviour
{
    private PlayerController player;
    private Rigidbody2D rb;
    private PlayerStatsSO stats;

    private Vector2 lookDir;

    public void Init(PlayerController player)
    {
        this.player = player;
        this.rb = player.rb;
        this.stats = player.stats;
    }

    public void SetLookDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.001f) return;
        lookDir = direction.normalized;
    }

    public void Tick()
    {
        Rotate();
    }

    private void Rotate()
    {
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }


    public void ApplyRecoil(Vector3 direction)
    {
        Debug.Log("Applying recoil to player.");
        rb.AddForce(direction * -stats.moveSpeed, ForceMode2D.Impulse);
    }
}
