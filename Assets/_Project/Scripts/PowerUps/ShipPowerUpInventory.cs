using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(ShipNetwork))]
public class ShipPowerUpInventory : NetworkBehaviour {
	private struct HeldPowerUp {
		public PowerUpSO so;
		public int remainingUses;
	}

	private HeldPowerUp? held = null;

	public bool HasHeld() {
		if (!IsServer) Debug.LogWarning("HasHeld called on client; result may be unreliable.");
		return held.HasValue;
	}

	public PowerUpSO GetHeldSO() {
		if (!IsServer) Debug.LogWarning("GetHeldSO called on client; result may be unreliable.");
		return held?.so;
	}

	// Store a projectile-type powerup (server-only). Replaces any existing held powerup.
	// Store a PowerUpSO in inventory (server-only). Replaces any existing held powerup.
	public void StorePowerUp(PowerUpSO so, int uses = 2) {
		if (!IsServer) return;
		if (so == null) return;

		if (held.HasValue) Debug.Log($"[PowerUp] Replacing held {held.Value.so.name} with {so.name} for {OwnerClientId}");

		held = new HeldPowerUp {
			so = so,
			remainingUses = Mathf.Max(1, uses)
		};
		Debug.Log($"[PowerUp] {so.name} stored for {OwnerClientId} with {held.Value.remainingUses} uses");
	}

	// Called by ShipCombat on server when firing to check if a held powerup should replace the normal bullet.
	// Returns true and the powerup type if replacement should be used.
	// Try consume held PowerUpSO for a shot. Returns true and the SO if consumed.
	public bool TryConsumeHeldReplacement(out PowerUpSO so) {
		so = null;
		if (!IsServer) return false;
		if (!held.HasValue) return false;

		var h = held.Value;
		so = h.so;
		h.remainingUses--;
		if (h.remainingUses <= 0) held = null;
		else held = h;
		return true;
	}

	// Force-clear held powerup (server-only)
	public void ClearHeld() {
		if (!IsServer) return;
		held = null;
	}
}

