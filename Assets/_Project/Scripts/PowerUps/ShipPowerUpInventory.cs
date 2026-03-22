using System;
using Unity.Netcode;
using UnityEngine;

public struct HeldPowerUpData : INetworkSerializable {
	public PowerUpType powerUpType;
	public int remainingUses;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter {
		serializer.SerializeValue(ref powerUpType);
		serializer.SerializeValue(ref remainingUses);
	}

	public HeldPowerUpData(PowerUpType type = PowerUpType.None, int uses = 0) {
		powerUpType = type;
		remainingUses = uses;
	}

	public override string ToString() {
		return $"{powerUpType} ({remainingUses} uses left)";
	}
}

[RequireComponent(typeof(ShipNetwork))]
public class ShipPowerUpInventory : NetworkBehaviour {
	[Title("SO References")]
	[SerializeField] private PowerUpDatabaseSO powerUpDatabase;
	private ShipNetwork ship;

	private NetworkVariable<HeldPowerUpData> held = new NetworkVariable<HeldPowerUpData>(
		new HeldPowerUpData(),
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);

	private void Awake() {
		ship = GetComponent<ShipNetwork>();
	}

	public bool HasHeld() {
		if (!IsServer)
			Debug.LogWarning("HasHeld called on client; result may be unreliable.");
		return held.Value.powerUpType != PowerUpType.None;
	}

	// Store a projectile-type powerup (server-only). Replaces any existing held powerup.
	// Store a PowerUpSO in inventory (server-only). Replaces any existing held powerup.
	public void StorePowerUp(PowerUpSO so, int uses = 2) {
		if (!IsServer) return;
		if (so == null) return;

		if (HasHeld())
			Debug.Log($"[PowerUp] Replacing held {held.Value.powerUpType} with {so.Type} for {OwnerClientId}");

		held.Value = new HeldPowerUpData(so.Type, Math.Max(1, uses));

		Debug.Log($"[PowerUp] {so.name} stored for {OwnerClientId} with {held.Value.remainingUses} uses");
	}

	// Called by ShipCombat on server when firing to check if a held powerup should replace the normal bullet.
	// Returns true and the powerup type if replacement should be used.
	// Try consume held PowerUpSO for a shot. Returns true and the SO if consumed.
	public bool TryConsumeHeldReplacement() {
		if (!IsServer) return false;
		if (!HasHeld()) return false;

		HeldPowerUpData h = held.Value;
		h.remainingUses--;
		powerUpDatabase.GetByType(h.powerUpType)?.Trigger(ship);

		if (h.remainingUses <= 0) held.Value = new HeldPowerUpData();
		else held.Value = h;

		return true;
	}

	// Force-clear held powerup (server-only)
	public void ClearHeld() {
		if (!IsServer) return;
		held.Value = new HeldPowerUpData();
	}
}

