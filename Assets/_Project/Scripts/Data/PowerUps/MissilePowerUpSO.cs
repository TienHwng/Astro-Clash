using UnityEngine;

[CreateAssetMenu(fileName = "MissilePowerUp", menuName = "Scriptable Objects/Power Up/Missile Power Up")]
public class MissilePowerUpSO : PowerUpSO {
	public override PowerUpType Type => PowerUpType.Missile;
	public override PowerUpTriggerType TriggerType => PowerUpTriggerType.Activated;

	public override void Trigger(ShipNetwork ship) {
		Debug.Log($"[MissilePowerUpSO] Triggered on {ship.name}");
	}
}
