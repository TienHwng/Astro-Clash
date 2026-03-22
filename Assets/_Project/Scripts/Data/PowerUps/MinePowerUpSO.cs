using UnityEngine;

[CreateAssetMenu(fileName = "MinePowerUp", menuName = "Scriptable Objects/Power Up/Mine Power Up")]
public class MinePowerUpSO : PowerUpSO {
	public override PowerUpType Type => PowerUpType.Mine;
	public override PowerUpTriggerType TriggerType => PowerUpTriggerType.Activated;

	public override void Trigger(ShipNetwork ship) {
		Debug.Log($"[MinePowerUpSO] Triggered on {ship.name}");
	}
}
