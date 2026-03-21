using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(PowerUpBase))]
public class PowerUpPickup : NetworkBehaviour {
	private PowerUpBase powerUp;

	public override void OnNetworkSpawn() {
		if (!IsServer) return;
		powerUp = GetComponent<PowerUpBase>();
		if (powerUp == null) {
			Debug.LogError("PowerUpPickup missing PowerUpBase component!");
			CleanupSelf();
		}
	}

	private void OnTriggerEnter2D(Collider2D other) {
		if (!IsServer) return;
		if (powerUp == null) return;
		if (!other.TryGetComponent<ShipNetwork>(out var ship)) return;

		var inv = ship.GetComponent<ShipPowerUpInventory>();
		// powerUp.ApplyServer(ship, powerUp.duration);
		// inv.StorePowerUp(powerUp.GetComponent<PowerUpSO>());

		CleanupSelf();
	}

	private void CleanupSelf() {
		if (NetworkObject != null && NetworkObject.IsSpawned) NetworkObject.Despawn();
		else Destroy(gameObject);
	}
}
