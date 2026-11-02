using System;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(ShipNetwork))]
public class ShipPowerUpInventory : NetworkBehaviour {
	[Title("SO References")]
	[SerializeField] private PowerUpDatabaseSO powerUpDatabase;
	private ShipNetwork ship;

	private NetworkVariable<PowerUpType> heldPowerUp = new NetworkVariable<PowerUpType>(PowerUpType.None);

	private void Awake() {
		ship = GetComponent<ShipNetwork>();
	}

	// The item currently held; replicated to every client, so the owner's HUD can read it.
	public PowerUpType Held => heldPowerUp.Value;

	public bool HasHeld() {
		if (!IsServer)
			Debug.LogWarning("HasHeld called on client; result may be unreliable.");
		return heldPowerUp.Value != PowerUpType.None;
	}

	// Store a projectile-type powerup (server-only). Replaces any existing held powerup.
	// Store a PowerUpSO in inventory (server-only). Replaces any existing held powerup.
	public void StorePowerUp(PowerUpSO so) {
		if (!IsServer) return;
		if (so == null) return;

		if (HasHeld())
			Debug.Log($"[PowerUp] Replacing held {heldPowerUp.Value.ToString()} with {so.Type} for {OwnerClientId}");

		heldPowerUp.Value = so.Type;

		Debug.Log($"[PowerUp] {so.Type.ToString()} stored for {OwnerClientId} with {heldPowerUp.Value.ToString()} uses");
	}

	// Server only: put an item in the hand, replacing whatever was there.
	public void StorePowerUp(PowerUpType type) {
		if (!IsServer) return;
		heldPowerUp.Value = type;
	}

	[ServerRpc]
	public void TryConsumePowerUpServerRpc() {
		if (!IsServer) return;
		if (!HasHeld()) return;
		if (ItemSystem.Instance == null) return;

		// The item is only used up if its effect applied (for example a repair kit is kept at full health).
		if (ItemSystem.Instance.ServerUseItem(ship, heldPowerUp.Value)) {
			heldPowerUp.Value = PowerUpType.None;
		}
	}
}

