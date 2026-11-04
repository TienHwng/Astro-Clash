using Unity.Collections;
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
	private CircleCollider2D hullCollider;
	private float hullRadius;
	private const float PilotHitboxScale = 0.55f; // the pilot sprite is a bit over half the size of a ship

	// Set by the host before spawning an AI pilot; ulong.MaxValue means a human player.
	private readonly NetworkVariable<ulong> botId = new NetworkVariable<ulong>(
		ulong.MaxValue,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);
	private ulong pendingBotId = ulong.MaxValue;
	private int botSkin;

	// The pilot's name, written by the owner (or by the host for bots) and shown above the ship.
	private readonly NetworkVariable<FixedString64Bytes> playerName = new NetworkVariable<FixedString64Bytes>(
		default,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Owner
	);
	private float spawnedAt;

	public string PlayerName {
		get {
			string name = playerName.Value.ToString();
			return string.IsNullOrEmpty(name) ? Bots.DisplayName(PlayerId) : name;
		}
	}
	public SpriteRenderer BodyRenderer => bodyRenderer;

	public int SkinIndex => skinIndex.Value;

	// Every ship currently spawned on this machine.
	public static readonly System.Collections.Generic.List<ShipNetwork> All = new System.Collections.Generic.List<ShipNetwork>();

	public static ShipNetwork Find(ulong playerId) {
		foreach (ShipNetwork ship in All) {
			if (ship != null && ship.PlayerId == playerId) return ship;
		}
		return null;
	}
	public bool IsBot => botId.Value != ulong.MaxValue;

	// The id used for scoring, damage and respawning: the client id for people, a Bots id for AI pilots.
	public ulong PlayerId => IsBot ? botId.Value : OwnerClientId;

	// Server only, before Spawn(): turns this ship into an AI pilot. The id is written to the network variable
	// in OnNetworkSpawn, once the variable is ready to be sent.
	public void ConfigureBot(ulong id, int skin) {
		pendingBotId = id;
		botSkin = skin;
	}

	[Title("Modules")]
	[SerializeField] private Transform cameraPivot;
	private void Awake() {
		ship = GetComponent<ShipController>();
		powerUpInventory = GetComponent<ShipPowerUpInventory>();
		gameObject.AddComponent<ShipShieldVisual>();

		hullCollider = GetComponent<CircleCollider2D>();
		if (hullCollider != null) hullRadius = hullCollider.radius;

		foreach (SpriteRenderer spriteRenderer in GetComponentsInChildren<SpriteRenderer>(true)) {
			if (spriteRenderer.gameObject.name == "Sprite") {
				bodyRenderer = spriteRenderer;
				break;
			}
		}
	}

	public override void OnNetworkSpawn() {
		if (IsServer && pendingBotId != ulong.MaxValue) botId.Value = pendingBotId;
		ship.Init();

		skinIndex.OnValueChanged += HandleSkinChanged;
		ship.health.IsPilot.OnValueChanged += HandlePilotChanged;
		if (IsBot) {
			if (IsServer) {
				skinIndex.Value = botSkin;
				playerName.Value = ToFixed(Bots.DisplayName(botId.Value));
			}
		} else if (IsOwner) {
			skinIndex.Value = ShipSkins.SelectedIndex;
			playerName.Value = ToFixed(PlayerProfile.Instance != null ? PlayerProfile.Instance.PlayerName : $"Player {OwnerClientId}");
		}
		spawnedAt = Time.time;
		gameObject.AddComponent<ShipNameTag>();
		gameObject.AddComponent<ShipFx>();
		if (IsOwner && !IsBot) gameObject.AddComponent<ShipAimGuide>();
		if (!All.Contains(this)) All.Add(this);
		ApplySkin(skinIndex.Value);
		GameEffects.WarpIn(transform.position, ShipSkins.TintFor(skinIndex.Value));

		// The host owns bots too, so check for them before taking the camera or reading local input.
		if (IsOwner && !IsBot) CameraHandler.Instance.SetTarget(cameraPivot);
		if (IsServer) {
			MatchManager.Instance.RegisterPlayer(PlayerId, this);
			ship.health.OnDied += HandleDeath;
			if (IsBot) gameObject.AddComponent<BotBrain>();
		}
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();
		All.Remove(this);

		skinIndex.OnValueChanged -= HandleSkinChanged;
		ship.health.IsPilot.OnValueChanged -= HandlePilotChanged;
		if (IsServer) {
			ship.health.OnDied -= HandleDeath;
		}
	}

	private void HandleSkinChanged(int previous, int current) {
		ApplySkin(current);
	}

	private void HandlePilotChanged(bool previous, bool current) {
		ApplySkin(skinIndex.Value);

		// The pilot is small, so its hitbox is too; every machine resizes it the same way.
		if (hullCollider != null) hullCollider.radius = current ? hullRadius * PilotHitboxScale : hullRadius;

		if (current) {
			// The hull just broke and the pilot ejected.
			GameEffects.ShipExplosion(transform.position);
			if (IsOwner && !IsBot) GameEffects.ShakeCamera(0.4f, 0.3f);
		} else {
			spawnedAt = Time.time; // rebuilt: blink through the short protection again
			GameEffects.WarpIn(transform.position, ShipSkins.TintFor(skinIndex.Value));
		}
	}

	[ClientRpc]
	private void PlayDeathEffectsClientRpc() {
		GameEffects.ShipExplosion(transform.position);
		if (IsOwner && !IsBot) GameEffects.ShakeCamera(0.45f, 0.35f);
	}

	private static FixedString64Bytes ToFixed(string text) {
		FixedString64Bytes fixedText = default;
		fixedText.CopyFromTruncated(text ?? string.Empty);
		return fixedText;
	}

	private void ApplySkin(int index) {
		if (bodyRenderer == null) return;

		// While only the pilot is left, show a small astronaut instead of the ship.
		if (ship.health.IsPilot.Value) {
			bodyRenderer.sprite = PilotSprite.Get();
			return;
		}

		Sprite sprite = ShipSkins.Get(index);
		if (sprite != null) bodyRenderer.sprite = sprite;
	}

	private void HandleDeath(ulong killerId) {
		if (!IsServer) return;

		// Classic mode: losing the hull ejects the pilot instead; only losing the pilot ends the round for this player.
		if (MatchRules.Mode == MatchMode.Classic && !ship.health.IsPilot.Value) {
			MatchManager.Instance.ReportShipDown(PlayerId, killerId);
			ship.health.EnterPilot();
			return;
		}

		MatchManager.Instance.OnPlayerDied(PlayerId, killerId);
		// Sent before the despawn so every screen still has the ship when the explosion plays.
		PlayDeathEffectsClientRpc();
		NetworkObject.Despawn();
	}

	private void Update() {
		ServerTick();
		HandleInput();
		BlinkWhileProtected();
	}

	// Blinks the ship during its spawn protection so everyone can see it cannot be hurt yet.
	private void BlinkWhileProtected() {
		if (bodyRenderer == null) return;
		float since = Time.time - spawnedAt;
		bool protectedNow = since < Health.SpawnProtectionSeconds;
		bodyRenderer.enabled = !protectedNow || Mathf.Repeat(since * 12f, 1f) < 0.5f;
	}

	private void HandleInput() {
		if (!IsOwner || IsBot) return;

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
