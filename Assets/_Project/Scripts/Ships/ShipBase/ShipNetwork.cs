using Unity.Netcode;
using UnityEngine;

public class ShipNetwork : NetworkBehaviour {
	private ShipController ship;
	private ShipPowerUpInventory powerUpInventory;

	[Title("Modules")]
	[SerializeField] private Transform cameraPivot;
	private void Awake() {
		ship = GetComponent<ShipController>();
		powerUpInventory = GetComponent<ShipPowerUpInventory>();
	}

	public override void OnNetworkSpawn() {
		ship.Init();
		if (IsOwner) CameraHandler.Instance.SetTarget(cameraPivot);
		if (IsServer) {
			MatchManager.Instance.RegisterPlayer(OwnerClientId, this);
			ship.health.OnDied += HandleDeath;
		}
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();
		if (IsServer) {
			ship.health.OnDied -= HandleDeath;
		}
	}

	private void HandleDeath(ulong killerId) {
		if (!IsServer) return;

		MatchManager.Instance.OnPlayerDied(OwnerClientId, killerId);
		NetworkObject.Despawn();
	}

	private void Update() {
		ServerTick();
		HandleInput();
	}

	private void HandleInput() {
		if (!IsOwner) return;

		ship.input.Tick();
		ship.cameraPivotHandler.Tick();

		Vector2 lookDir = (ship.input.MouseWorldPos - (Vector2)transform.position).normalized;
		ship.movement.SetLookDirectionServerRpc(lookDir);

		if (ship.input.ShootPressed)
			ship.combat.ShootServerRpc(ship.input.MouseWorldPos);

		if (ship.input.DashPressed) {
			ArcDashAbilityArgs args = new ArcDashAbilityArgs(ship.input.MouseWorldPos, ArcDashDirection.CounterClockwise);
			ship.abilities.arcDash.ServerTryActivateServerRpc(args);
		}
		if (ship.input.DashReleased) {
			ship.abilities.arcDash.ServerTryDeactivateServerRpc();
		}

		if (ship.input.TriggerPowerUpPressed)
			powerUpInventory.TryConsumePowerUpServerRpc();

		ship.input.ClearFrameInput();
	}

	private void FixedUpdate() {
		ship.abilities.FixedTick();
	}

	private void ServerTick() {
		if (!IsServer) return;
		ship.movement.Tick();
		ship.combat.Tick();
		ship.abilities.Tick();
	}

	public void ServerSyncPlayerSnapshot() {
		if (!IsServer) return;

		PlayerSnapshot snapshot = ship.CaptureSnapshot();
		SyncPlayerSnapshotClientRpc(snapshot);
	}

	[ClientRpc]
	private void SyncPlayerSnapshotClientRpc(PlayerSnapshot snapshot) {
		if (IsServer) return;
		ship.SyncPlayerSnapshot(snapshot);
	}
}
