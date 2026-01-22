using UnityEngine;
using Abilities;
using Unity.Netcode;
using NUnit.Framework;

public class PlayerArcDash : AbilityBase
{
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 20f;

    private Rigidbody2D rb;

    private Vector2 pivot;
    private float radius;
    private float currentAngle;
    private float direction;

    public override void Init(PlayerController player)
    {
        base.Init(player);
        rb = player.rb;
    }

    protected override void OnActivate()
    {
        Vector2 startPos = rb.position;
        pivot = owner.input.MouseWorldPos;

        radius = Vector2.Distance(startPos, pivot);
        if (radius < 0.2f)
        {
            Cancel();
            return;
        }

        Vector2 fromPivot = (startPos - pivot).normalized;
        currentAngle = Mathf.Atan2(fromPivot.y, fromPivot.x);

        direction = 1f;     // Clockwise
        OnActivateClientRpc(pivot, radius, currentAngle, direction);
    }
    [ClientRpc]
    private void OnActivateClientRpc(Vector2 pivot, float radius, float currentAngle, float direction)
    {
        if (IsServer) return;
        ActivateInternal();
    }

    private void FixedUpdate()
    {
        if (!isActive) return;

        float angularSpeed = dashSpeed / radius; // v = r * ω  =>  ω = v / r (rad/s)
        float deltaAngle = angularSpeed * Time.fixedDeltaTime * direction;

        currentAngle += deltaAngle;

        Vector2 newPos = pivot + new Vector2(Mathf.Cos(currentAngle), Mathf.Sin(currentAngle)) * radius;

        rb.MovePosition(newPos);
    }

    protected override void OnDeactivate()
    {
        rb.linearVelocity = Vector2.zero;
        OnDeactivateClientRpc();
    }

    [ClientRpc]
    private void OnDeactivateClientRpc()
    {
        if (IsServer) return;
        DeactivateInternal();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("ArcDash collided with " + collision.collider.name);
        if (!IsServer || !isActive) return;
        
        if (collision.collider.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(1);
        }
        Cancel();
    }
}
