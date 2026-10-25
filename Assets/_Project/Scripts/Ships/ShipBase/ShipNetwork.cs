using Unity.Netcode;
using UnityEngine;

public class ShipNetwork : NetworkBehaviour {
	private ShipController ship;
	private ShipPowerUpInventory powerUpInventory;

	// Which ship look this player picked in the menu; written by the owner, read by everyone.
	private readonly NetworkVariable<int> skinIndex = new NetworkVariable<int>(
		ShipSkins.DefaultIndex,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Owner
	);
	private SpriteRenderer bodyRenderer;

	public int SkinIndex => skinIndex.Value;

	[Title("Modules")]
	[SerializeField] private Transform cameraPivot;
	private void Awake() {
		ship = GetComponent<ShipController>();
		powerUpInventory = GetComponent<ShipPowerUpInventory>();
		gameObject.AddComponent<ShipShieldVisual>();

		foreach (SpriteRenderer spriteRenderer in GetComponentsInChildren<SpriteRenderer>(true)) {
			if (spriteRenderer.gameObject.name == "Sprite") {
				bodyRenderer = spriteRenderer;
				break;
			}
		}
	}

	public override void OnNetworkSpawn() {
		ship.Init();

		skinIndex.OnValueChanged += HandleSkinChanged;
		if (IsOwner) skinIndex.Value = ShipSkins.SelectedIndex;
		ApplySkin(skinIndex.Value);

		if (IsOwner) CameraHandler.Instance.SetTarget(cameraPivot);
		if (IsServer) {
			MatchManager.Instance.RegisterPlayer(OwnerClientId, this);
			ship.health.OnDied += HandleDeath;
		}
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();
		skinIndex.OnValueChanged -= HandleSkinChanged;
		if (IsServer) {
			ship.health.OnDied -= HandleDeath;
		}
	}

	// Called by the owner to change the ship look while it is already spawned.
	public void SetSkin(int index) {
		if (IsOwner) skinIndex.Value = index;
	}

	private void HandleSkinChanged(int previous, int current) {
		ApplySkin(current);
	}

	private void ApplySkin(int index) {
		if (bodyRenderer == null) return;

		Sprite sprite = ShipSkins.Get(index);
		if (sprite != null) bodyRenderer.sprite = sprite;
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
			ArcDashAbilityArgs args = new ArcDashAbilityArgs(ship.input.DashPivot, ship.input.DashDirection);
			ship.abilities.arcDash.ServerTryActivateServerRpc(args);
		}
		if (ship.input.DashDirectionChanged) {
			ship.abilities.arcDash.SetDirectionServerRpc(ship.input.DashDirection);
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
