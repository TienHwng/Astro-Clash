using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody2D))]
public class BulletNetwork : NetworkBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 2f;

    [Header("Damage")]
    [SerializeField] private int damageAmount = 1;

    private Rigidbody2D rb;
    private Vector2 direction;
    private ulong ownerId;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void InitOwner(ulong ownerId)
    {
        this.ownerId = ownerId;
    }

    [ClientRpc]
    public void InitClientRpc(Vector2 dir)
    {
        direction = dir.normalized;
        rb.linearVelocity = direction * speed;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer) Invoke(nameof(Despawn), lifetime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsServer) return;

        Collider2D collider = collision.collider;

        if (collider.TryGetComponent<IDamageable>(out var damageable)) 
            damageable.TakeDamage(damageAmount, ownerId);

        if (collider.TryGetComponent<PlayerNetwork>(out var network)) 
            network.ServerSyncPlayerSnapshot();
        Despawn();
    }

    private void Despawn()
    {
        if (NetworkObject.IsSpawned) NetworkObject.Despawn();
    }
}
