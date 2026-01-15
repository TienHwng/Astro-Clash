using Sirenix.OdinInspector;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Title("Bullet Settings")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 2f;

    [Title("Bullet Attributes")]
    [SerializeField] private int damageAmount = 1;

    private Rigidbody2D rb;

    public void Init(Vector2 direction)
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(damageAmount);
            Destroy(gameObject);
        }
    }
}
