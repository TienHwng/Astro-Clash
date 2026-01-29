using UnityEngine;

public class PlayerController : MonoBehaviour, IDamageable
{
    [Title("Modules")]      // Odin Inspector attribute
    public PlayerInputHandler input;
    public PlayerMovement movement;
    public PlayerCombat combat;
    public PlayerAbilities abilities;
    public PlayerCameraPivot cameraPivotHandler;

    [Header("Data")]
    public PlayerStatsSO stats;
    [HideInInspector] public Rigidbody2D rb;

    public void Init()
    {
        rb = GetComponent<Rigidbody2D>();
        input.Init(this);
        movement.Init(this);
        combat.Init(this);
        abilities.Init(this);
    }

    public void TakeDamage(int amount)
    {
        Debug.Log($"Player took {amount} damage.");
    }

    public PlayerSnapshot CaptureSnapshot()
    {
        return new PlayerSnapshot(
            position: rb.position,
            velocity: rb.linearVelocity
        );
    }

    public void SyncPlayerSnapshot(PlayerSnapshot playerState)
    {
        rb.position = playerState.position;
        rb.linearVelocity = playerState.velocity;
    }
}
