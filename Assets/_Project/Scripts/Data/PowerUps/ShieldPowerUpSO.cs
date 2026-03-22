using UnityEngine;

[CreateAssetMenu(fileName = "ShieldPowerUp", menuName = "Scriptable Objects/Power Up/Shield Power Up")]
public class ShieldPowerUpSO : PowerUpSO {
	public override PowerUpType Type => PowerUpType.Shield;
	public override PowerUpTriggerType TriggerType => PowerUpTriggerType.Instant;

	public override void Trigger(ShipNetwork ship) {
		Debug.Log($"[ShieldPowerUpSO] Triggered on {ship.name}");
	}
}
