using Unity.Netcode;
using UnityEngine;

public class ShipNetwork : NetworkBehaviour {
	private ShipController player;
	[Title("Modules")]
	[SerializeField] private Transform cameraPivot;
	private void Awake() {
		player = GetComponent<ShipController>();
	}

	public override void OnNetworkSpawn() {
		player.Init();
		if (IsOwner) CameraHandler.Instance.SetTarget(cameraPivot);
		if (IsServer) {
			player.health.OnDied += HandleDeath;
		}
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();
		if (IsServer) {
			player.health.OnDied -= HandleDeath;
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

		player.input.Tick();
		player.cameraPivotHandler.Tick();

		Vector2 lookDir = (player.input.MouseWorldPos - (Vector2)transform.position).normalized;
		player.movement.SetLookDirectionServerRpc(lookDir);

		if (player.input.ShootPressed) player.combat.ShootServerRpc(lookDir);
		if (player.input.dashPressed) {
			ArcDashAbilityArgs args = new ArcDashAbilityArgs(player.input.MouseWorldPos, ArcDashDirection.CounterClockwise);
			player.abilities.arcDash.ServerTryActivateServerRpc(args);
		}
		if (player.input.dashReleased) {
			player.abilities.arcDash.ServerTryDeactivateServerRpc();
		}

		player.input.ClearFrameInput();
	}

	private void FixedUpdate() {
		player.abilities.FixedTick();
	}

	private void ServerTick() {
		if (!IsServer) return;
		player.movement.Tick();
		player.combat.Tick();
		player.abilities.Tick();
	}

	public void ServerSyncPlayerSnapshot() {
		if (!IsServer) return;

		PlayerSnapshot snapshot = player.CaptureSnapshot();
		SyncPlayerSnapshotClientRpc(snapshot);
	}

	[ClientRpc]
	private void SyncPlayerSnapshotClientRpc(PlayerSnapshot snapshot) {
		if (IsServer) return;
		player.SyncPlayerSnapshot(snapshot);
	}
}
