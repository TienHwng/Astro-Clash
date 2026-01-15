using UnityEngine;

public class WoodenCrate : MonoBehaviour, IDamageable
{
    public void TakeDamage(int damageAmount)
    {
        Debug.Log($"Wooden crate destroyed");
        Destroy(gameObject);
    }
}
