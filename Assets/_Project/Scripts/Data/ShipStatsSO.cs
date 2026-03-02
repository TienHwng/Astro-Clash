using UnityEngine;

[CreateAssetMenu(fileName = "ShipStatsSO", menuName = "Scriptable Objects/Ship", order = 0)]
public class ShipStatsSO : ScriptableObject {
	[Title("Basic Stats")]
	public float recoilForce = 8f;
	public int maxHealth = 1;
	public int maxAmmo = 3;
	public float reloadPerBullet = 1.2f;

	[Title("Dash Stats")]
	public float arcDashSpeed = 40f;
	public float arcDashDuration = 1f;
	public float arcDashCooldown = 2.5f;
}
