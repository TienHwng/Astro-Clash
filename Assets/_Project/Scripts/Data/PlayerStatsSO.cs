using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsSO", menuName = "Scriptable Objects/Player Stats", order = 0)]
public class PlayerStatsSO : ScriptableObject
{
    [Title("Movement")]
    public float moveSpeed = 5f;
    public float dashDistance = 2.5f;

    [Title("Combat")]
    public int maxAmmo = 3;
    public float reloadPerBullet = 1.5f;
    public int maxHealth = 1;
}
