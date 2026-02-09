using UnityEngine;

[CreateAssetMenu(fileName = "ShipStatsSO", menuName = "Scriptable Objects/Ship", order = 0)]
public class ShipStatsSO : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float dashDistance = 2.5f;

    [Header("Combat")]
    public int maxHealth = 1;
    public int maxAmmo = 3;
    public float reloadPerBullet = 1.5f;
}
