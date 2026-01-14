using Sirenix.OdinInspector;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Title("Modules")]      // Odin Inspector attribute
    public PlayerInputHandler input;
    public PlayerMovement movement;
    public PlayerCombat combat;

    [Header("Data")]
    public PlayerStatsSO stats;
    public Rigidbody2D rb;

    private void Awake()
    {
        input.Init(this);
        movement.Init(this);
        combat.Init(this);
        //health.Init(this);
    }

    private void Update()
    {
        input.Tick();
        movement.Tick();
        combat.Tick();
    }
}
