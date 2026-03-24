using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class ShipCombat : NetworkBehaviour {
	[Title("Combat Module")] // Odin Inspector attribute
	[SerializeField] private Transform firePoint;
	[SerializeField] private GameObject bulletPrefab;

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
		if (Ammo.Value >= stats.maxAmmo) return;

		reloadTimer += Time.deltaTime;
		if (reloadTimer >= stats.reloadPerBullet) {
			Ammo.Value++;
			reloadTimer = 0f;
		}
	}

	// Server-side shoot method
	[ServerRpc]
	public void ShootServerRpc(Vector2 targetPosition) {
		if (!IsServer) return;
		if (Ammo.Value <= 0) return;
		Ammo.Value--;

		GameObject bullet = Instantiate(
			bulletPrefab,
			firePoint.position,
			Quaternion.identity
		);

		float targetDistance = (targetPosition - player.rb.position).magnitude;
		float minDistance = (new Vector2(firePoint.position.x, firePoint.position.y) - player.rb.position).magnitude;
		targetPosition = targetDistance < minDistance ? (Vector2)firePoint.position + (((Vector2)firePoint.position - player.rb.position).normalized * 0.05f) : targetPosition;
		bullet.GetComponent<NetworkObject>().Spawn();
		bullet.GetComponent<ProjectileBase>().Init(targetPosition, OwnerClientId);
		// bullet.GetComponent<BulletNetwork>().InitClientRpc(dir);

		//Delay specifically for LaserBulelt
		float delay = 0f;
		if (bullet.GetComponent<ProjectileBase>() is LaserNetwork laser)
			delay = laser.GetDelay();

		PlayerSnapshot snapshot = player.CaptureSnapshot();
		ShootClientRpc(targetPosition, snapshot, delay);

		
	}

	[ClientRpc]
	private void ShootClientRpc(Vector2 targetPosition, PlayerSnapshot playerState, float delay) {
		Vector2 dir = (targetPosition - player.rb.position).normalized;
		player.SyncPlayerSnapshot(playerState);
		player.movement.ApplyRecoil(dir);
		//StartCoroutine(DelayedRecoil(dir, delay));
	}

	/*private IEnumerator DelayedRecoil(Vector2 dir, float delay) {
		if (delay > 0f) yield return new WaitForSeconds(delay);
		player.movement.ApplyRecoil(dir);
	}*/
	//Incase there is another delayed recoil bullet related
}
