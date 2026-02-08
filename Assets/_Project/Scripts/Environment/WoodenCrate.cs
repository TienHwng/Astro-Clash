using Unity.Netcode;
using UnityEngine;

public class WoodenCrate : NetworkBehaviour, IDamageable
{
    public void TakeDamage(int damageAmount, ulong dealerId)
    {
        if (!IsServer) return;
        GetComponent<NetworkObject>().Despawn();
    }
}
