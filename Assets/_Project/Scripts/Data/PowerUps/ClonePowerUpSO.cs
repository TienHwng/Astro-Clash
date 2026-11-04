using UnityEngine;

[CreateAssetMenu(fileName = "ClonePowerUp", menuName = "Scriptable Objects/Power Up/Clone Power Up")]
public class ClonePowerUpSO : PowerUpSO {
	public override PowerUpType Type => PowerUpType.Clone;
	public override PowerUpTriggerType TriggerType => PowerUpTriggerType.Instant;

	public override void Trigger(ShipNetwork ship) {
		Debug.Log($"[ClonePowerUpSO] Triggered on {ship.name}");
	}
}
