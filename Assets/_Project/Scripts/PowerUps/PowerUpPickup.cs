using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PowerUpPickup : NetworkBehaviour {
	[SerializeField] private PowerUpSO powerUp;

	private void OnTriggerEnter2D(Collider2D other) {
		if (!IsServer) return;
		if (powerUp == null) {
			Debug.LogWarning("PowerUpPickup has no PowerUpSO assigned.");
			return;
		}

		if (!other.TryGetComponent<ShipNetwork>(out var ship)) return;

		var inv = ship.GetComponent<ShipPowerUpInventory>();
		if (inv != null) {
			if (powerUp.TriggerType == PowerUpTriggerType.Activated)
				inv.StorePowerUp(powerUp);
			else if (powerUp.TriggerType == PowerUpTriggerType.Instant)
				powerUp.Trigger(ship);

			Debug.Log($"[PowerUpPickup] {name} picked up by {other.name}");
			CleanupSelf();
		} else {
			Debug.LogWarning($"Ship {other.name} has no ShipPowerUpInventory; cannot store powerup.");
		}
	}

	private void CleanupSelf() {
		NetworkObject.Despawn(true);
	}
}
