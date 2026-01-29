using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerAbilities : MonoBehaviour
{
    private PlayerController player;

    [Title("Abilities")] // Odin Inspector attribute
    public PlayerArcDash arcDash;

    public void Init(PlayerController owner)
    {
        this.player = owner;
        arcDash?.Init(owner, owner.GetComponent<PlayerNetwork>());
    }

    // Server-side tick
    public void Tick()
    {
        arcDash?.Tick();
    }

    public void FixedTick()
    {
        arcDash?.FixedTick();
    }
}
