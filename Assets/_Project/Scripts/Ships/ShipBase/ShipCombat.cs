using Unity.Netcode;
using UnityEngine;

public class ShipCombat : NetworkBehaviour {
	[Title("Combat Module")] // Odin Inspector attribute
	[SerializeField] private Transform firePoint;
	[SerializeField] private GameObject bulletProjectilePrefab;

	private GameObject overheadProjectilePrefab = null;
	private int overheadUses = 0;

	private ShipController player;
	private ShipStatsSO stats;

	[ReadOnly]
	public NetworkVariable<int> Ammo = new NetworkVariable<int>(
		0,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);

	private float reloadTimer;
	private const float PilotThrust = 7f;

	// For the HUD (the FIRE button's ammo pips).
	public int MaxAmmo => stats != null ? stats.maxAmmo : 0;
	public float ReloadSeconds => stats != null ? stats.reloadPerBullet : 1f;
	public bool IsPilot => player != null && player.health != null && player.health.IsPilot.Value;

	public void Init(ShipController player) {
		this.player = player;
		this.stats = player.stats;
		if (IsServer) this.Ammo.Value = stats.maxAmmo;
		this.reloadTimer = 0f;
	}
	public override void OnNetworkSpawn() {
		if (!IsServer) return;
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();

		if (!IsServer) return;
	}

	// Server-side tick
	public void Tick() {
		if (IsServer) HandleReload();
	}

	private void HandleReload() {
		if (!IsServer) return;
		if (Ammo.Value >= stats.maxAmmo) return;

		reloadTimer += Time.deltaTime;
		if (reloadTimer >= stats.reloadPerBullet) {
			Ammo.Value++;
			reloadTimer = 0f;
		}
	}

	public void SetOverheadProjectile(GameObject projectilePrefab, int uses) {
		if (!IsServer) return;
		this.overheadProjectilePrefab = projectilePrefab;
		this.overheadUses = uses;
	}

	private GameObject GetProjectile() {
		if (!IsServer) return bulletProjectilePrefab;

		if (overheadProjectilePrefab != null && overheadUses > 0) {
			overheadUses--;
			return overheadProjectilePrefab;
		} else {
			overheadProjectilePrefab = bulletProjectilePrefab;
			return bulletProjectilePrefab;
		}
	}

	// Server-side shoot method
	[ServerRpc]
	public void ShootServerRpc(Vector2 targetPosition) {
		if (!IsServer) return;
		if (MatchManager.Instance != null && MatchManager.Instance.IsCountingDown) return; // aim only until FIGHT!

		// A pilot cannot shoot; FIRE pushes it toward the aim point instead.
		if (player.health != null && player.health.IsPilot.Value) {
			Vector2 thrust = (targetPosition - player.rb.position).normalized;
			PilotThrustClientRpc(thrust, player.CaptureSnapshot());
			return;
		}

		if (Ammo.Value <= 0) return;
		Ammo.Value--;

		GameObject bullet = Instantiate(
			GetProjectile(),
			firePoint.position,
			Quaternion.identity
		);

		float targetDistance = (targetPosition - player.rb.position).magnitude;
		float minDistance = (new Vector2(firePoint.position.x, firePoint.position.y) - player.rb.position).magnitude;
		targetPosition = targetDistance < minDistance ? (Vector2)firePoint.position + (((Vector2)firePoint.position - player.rb.position).normalized * 0.05f) : targetPosition;
		bullet.GetComponent<NetworkObject>().Spawn();
		ShipNetwork shooter = GetComponentInParent<ShipNetwork>();
		bullet.GetComponent<BulletNetwork>().Init(targetPosition, shooter != null ? shooter.PlayerId : OwnerClientId);
		// bullet.GetComponent<BulletNetwork>().InitClientRpc(dir);

		PlayerSnapshot snapshot = player.CaptureSnapshot();
		ShootClientRpc(targetPosition, snapshot);
	}

	// Spread Shot (an item, called on the host): a fan of normal bullets from the nose, without using ammo.
	// The item system applies the kick and syncs it.
	public void ServerFireSpread(Vector2 direction, int count, float fanDegrees) {
		if (!IsServer) return;
		ShipNetwork shooter = GetComponentInParent<ShipNetwork>();
		ulong ownerId = shooter != null ? shooter.PlayerId : OwnerClientId;
		// All bullets start at the same point: without this they hit each other at once and vanish (a bullet is
		// removed on any collision), so none of the fan was ever seen.
		var fan = new System.Collections.Generic.List<Collider2D>();
		for (int i = 0; i < count; i++) {
			float angle = count == 1 ? 0f : Mathf.Lerp(-fanDegrees / 2f, fanDegrees / 2f, i / (count - 1f));
			Vector2 dir = Quaternion.Euler(0f, 0f, angle) * direction;
			GameObject bullet = Instantiate(bulletProjectilePrefab, firePoint.position, Quaternion.identity);
			Collider2D[] colliders = bullet.GetComponents<Collider2D>();
			foreach (Collider2D mine in colliders) {
				foreach (Collider2D other in fan) Physics2D.IgnoreCollision(mine, other);
			}
			fan.AddRange(colliders);
			bullet.GetComponent<NetworkObject>().Spawn();
			bullet.GetComponent<BulletNetwork>().Init((Vector2)firePoint.position + dir * 10f, ownerId);
		}
	}

	[ClientRpc]
	private void PilotThrustClientRpc(Vector2 direction, PlayerSnapshot playerState) {
		player.SyncPlayerSnapshot(playerState);
		player.rb.AddForce(direction * PilotThrust, ForceMode2D.Impulse);
	}

	[ClientRpc]
	private void ShootClientRpc(Vector2 targetPosition, PlayerSnapshot playerState) {
		Vector2 dir = (targetPosition - player.rb.position).normalized;
		player.SyncPlayerSnapshot(playerState);
		player.movement.ApplyRecoil(dir);
		GameEffects.MuzzleFlash(firePoint.position, dir);
		MatchStats.ShotFired(GetComponentInParent<ShipNetwork>());

		if (AudioManager.Instance != null) AudioManager.Instance.PlayFire(firePoint.position);
	}
}
