using Unity.Netcode;
using Unity.Services.Matchmaker.Models;
using UnityEngine;

[CreateAssetMenu(fileName = "LazerPowerUp", menuName = "Scriptable Objects/Power Up/Lazer Power Up")]
public class LazerPowerUpSO : PowerUpSO {
	public override PowerUpType Type => PowerUpType.Lazer;
	public override PowerUpTriggerType TriggerType => PowerUpTriggerType.Activated;

	[SerializeField] private GameObject lazerProjectilePrefab;
	[SerializeField] private int uses = 2;

	public override void Trigger(ShipNetwork ship) {
		if (!NetworkManager.Singleton.IsServer) return;
		if (ship == null) return;
		Debug.Log($"[LazerPowerUpSO] Triggered on {ship.name}");

		// ShipCombat shipCombat = ship.GetComponent<ShipController>().combat;
		// shipCombat.SetOverheadProjectile(lazerProjectilePrefab, uses);
	}
}
