using Sirenix.OdinInspector;
using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    [Title("Modules")]      // Odin Inspector attribute
    public PlayerInputHandler input;
    public PlayerMovement movement;
    public PlayerCombat combat;

    [Header("Data")]
    public PlayerStatsSO stats;
    [HideInInspector] public Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        input.Init(this);
        movement.Init(this);
        combat.Init(this);
    }

    private void Update()
    {
        input.Tick();
        movement.Tick();
        combat.Tick();
    }

    public void TakeDamage(int amount)
    {
        Debug.Log($"Player took {amount} damage.");
    }
}
