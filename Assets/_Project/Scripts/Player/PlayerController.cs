using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Title("Modules")]
    public PlayerInputHandler input;
    public PlayerMovement movement;
    public PlayerCombat combat;
    public PlayerAbilities abilities;
    public PlayerCameraPivot cameraPivotHandler;
    public Health health;

    [Header("Data")]
    public PlayerStatsSO stats;
    [HideInInspector] public Rigidbody2D rb;

    public void Init()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        input.Init(this);
        movement.Init(this);
        combat.Init(this);
        abilities.Init(this);
        health.Init(stats.maxHealth);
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
