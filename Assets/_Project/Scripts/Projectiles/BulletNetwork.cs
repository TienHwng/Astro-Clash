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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init(Vector2 dir)
    {
        Debug.Log ("Bullet initialized on server with direction: " + direction);
        direction = dir.normalized;
        // rb.linearVelocity = direction * speed;

        InitClientRpc(dir);
    }

    [ClientRpc]
    public void InitClientRpc(Vector2 dir)
    {
        Debug.Log ("Bullet initialized on client with direction: " + direction);
        direction = dir.normalized;
        rb.linearVelocity = direction * speed;

    }

    private void FixedUpdate()
    {
        if (!IsServer) return;
        rb.linearVelocity = direction * speed;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            Invoke(nameof(Despawn), lifetime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(damageAmount);
            Despawn();
        }
    }

    private void Despawn()
    {
        if (NetworkObject.IsSpawned) NetworkObject.Despawn();
    }
}
