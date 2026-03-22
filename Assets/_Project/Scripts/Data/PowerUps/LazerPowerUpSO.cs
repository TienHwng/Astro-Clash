using Unity.Services.Matchmaker.Models;
using UnityEngine;

[CreateAssetMenu(fileName = "LazerPowerUp", menuName = "Scriptable Objects/Power Up/Lazer Power Up")]
public class LazerPowerUpSO : PowerUpSO {
	public override PowerUpType Type => PowerUpType.Lazer;
	public override PowerUpTriggerType TriggerType => PowerUpTriggerType.Activated;

	public override void Trigger(ShipNetwork ship) {
		Debug.Log($"[LazerPowerUpSO] Triggered on {ship.name}");
	}
}
