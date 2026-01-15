using Unity.Netcode;
using UnityEngine;

public class WoodenCrate : NetworkBehaviour, IDamageable
{
    public void TakeDamage(int damageAmount)
    {
        if (!IsServer) return;
        GetComponent<NetworkObject>().Despawn();
    }
}
