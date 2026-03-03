using Unity.Netcode;
using UnityEngine;

public class ProjectileBase : NetworkBehaviour, IProjectile {
	[Header("Movement")]
	[SerializeField] protected float speed = 20f;
	[SerializeField] protected float lifetime = 2f;

	[Header("Damage")]
	[SerializeField] protected int damageAmount = 1;

	protected Rigidbody2D rb;
	protected Vector2 direction;
	protected ulong ownerId;

	protected void Awake() {
		rb = GetComponent<Rigidbody2D>();
	}

	public void Init(Vector2 dir) {

	}

	public void InitOwner(ulong ownerId) {
		this.ownerId = ownerId;
	}

	[ClientRpc]
	public void InitClientRpc(Vector2 dir) {
		direction = dir.normalized;
		rb.linearVelocity = direction * speed;
	}

	public override void OnNetworkSpawn() {
		if (IsServer) Invoke(nameof(Despawn), lifetime);
	}

	protected void OnCollisionEnter2D(Collision2D collision) {
		if (!IsServer) return;

		Collider2D collider = collision.collider;

		if (collider.TryGetComponent<IDamageable>(out var damageable))
			damageable.TakeDamage(damageAmount, ownerId);

		if (collider.TryGetComponent<ShipNetwork>(out var network))
			network.ServerSyncPlayerSnapshot();
		Despawn();
	}

	protected void Despawn() {
		if (NetworkObject.IsSpawned) NetworkObject.Despawn();
	}
}
