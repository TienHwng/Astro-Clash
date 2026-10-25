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
		bullet.GetComponent<BulletNetwork>().Init(targetPosition, OwnerClientId);
		// bullet.GetComponent<BulletNetwork>().InitClientRpc(dir);

		PlayerSnapshot snapshot = player.CaptureSnapshot();
		ShootClientRpc(targetPosition, snapshot);
	}

	[ClientRpc]
	private void ShootClientRpc(Vector2 targetPosition, PlayerSnapshot playerState) {
		Vector2 dir = (targetPosition - player.rb.position).normalized;
		player.SyncPlayerSnapshot(playerState);
		player.movement.ApplyRecoil(dir);

		if (AudioManager.Instance != null) AudioManager.Instance.PlayFire(firePoint.position);
	}
}
