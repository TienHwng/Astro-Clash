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

	protected virtual void Awake() {
		rb = GetComponent<Rigidbody2D>();
	}

	public virtual void Init(Vector2 targetPosition, ulong ownerId) {
		this.direction = (targetPosition - (Vector2)transform.position).normalized;
		this.ownerId = ownerId;
		InitClientRpc(this.direction, this.ownerId);
	}

	[ClientRpc]
	public virtual void InitClientRpc(Vector2 dir, ulong ownerId) {
		this.direction = dir;
		this.ownerId = ownerId;
		ApplyMovement();
	}

	public override void OnNetworkSpawn() {
		if (IsServer) Invoke(nameof(Despawn), lifetime);
	}

	protected virtual void ApplyMovement() {
		if (rb != null) {
			rb.linearVelocity = direction * speed;
		}
	}

	protected virtual void OnCollisionEnter2D(Collision2D collision) {
		if (!IsServer) return;
		HandleHit(collision.collider);
	}

	protected virtual void OnTriggerEnter2D(Collider2D collider) {
		if (!IsServer) return;
		HandleHit(collider);
	}
	protected virtual void HandleHit(Collider2D collider) {
		if (collider.TryGetComponent<IDamageable>(out var damageable)) {
			damageable.TakeDamage(damageAmount, ownerId);
		}

		if (collider.TryGetComponent<ShipNetwork>(out var network)) {
			network.ServerSyncPlayerSnapshot();
		}

		OnHitEffects();
		Despawn();
	}

	protected virtual void OnHitEffects() {

	}

	protected virtual void Despawn() {
		if (NetworkObject.IsSpawned) NetworkObject.Despawn();
	}
}
