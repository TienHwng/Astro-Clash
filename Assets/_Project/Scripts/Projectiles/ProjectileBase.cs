using System.Collections.Generic;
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

	// Every projectile flying right now, so the HUD does not have to search the scene each frame.
	public static readonly List<ProjectileBase> Active = new List<ProjectileBase>();

	// The player id of whoever fired it (a client id, or a Bots id).
	public ulong OwnerId => ownerId;
	// Current velocity, read by bots to see whether a shot is coming at them.
	public Vector2 Velocity => rb != null ? rb.linearVelocity : Vector2.zero;

	protected virtual void Awake() {
		rb = GetComponent<Rigidbody2D>();
	}

	public virtual void Init(Vector2 targetPosition, ulong ownerId) {
		this.direction = (targetPosition - (Vector2)transform.position).normalized;
		this.ownerId = ownerId;
		IgnoreShooter();
		InitClientRpc(this.direction, this.ownerId);
	}

	[ClientRpc]
	public virtual void InitClientRpc(Vector2 dir, ulong ownerId) {
		this.direction = dir;
		this.ownerId = ownerId;
		IgnoreShooter();
		ApplyMovement();

		// Bullets take the colour of the ship that fired them, so you can tell whose shots are coming.
		ShipNetwork shooter = ShipNetwork.Find(ownerId);
		SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
		if (shooter != null && sprite != null) sprite.color = ShipSkins.TintFor(shooter.SkinIndex);
	}

	public override void OnNetworkSpawn() {
		Active.Add(this);
		if (IsServer) Invoke(nameof(Despawn), lifetime);
	}

	public override void OnNetworkDespawn() {
		Active.Remove(this);
		MatchStats.BulletGone(ownerId, transform.position);
		HitDirectionIndicator.ProjectileGone(ownerId, transform.position, rb != null ? rb.linearVelocity : Vector2.zero);
		base.OnNetworkDespawn();
	}

	public override void OnDestroy() {
		Active.Remove(this);
		base.OnDestroy();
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

	// A shot never touches the ship that fired it. A dash (25 units/s) is faster than a bullet (20), so a ship that
	// fired and then dashed the same way used to catch its own bullet; with one hull in Classic that showed up
	// as "SELF-DESTRUCTED", mostly for bots, which shoot at a target and then dash at it.
	private void IgnoreShooter() {
		ShipNetwork shooter = ShipNetwork.Find(ownerId);
		if (shooter == null) return;
		foreach (Collider2D mine in GetComponentsInChildren<Collider2D>()) {
			foreach (Collider2D theirs in shooter.GetComponentsInChildren<Collider2D>()) Physics2D.IgnoreCollision(mine, theirs);
		}
	}

	private bool IsShooter(Collider2D collider) {
		ShipNetwork ship = collider.GetComponentInParent<ShipNetwork>();
		return ship != null && ship.PlayerId == ownerId;
	}

	protected virtual void HandleHit(Collider2D collider) {
		if (IsShooter(collider)) return; // in case a collider was added after the shot (the pilot's hitbox resize)
		// A ship also carries a trigger sensor for dash collisions (AbilityCollisionDetector), as large as its body but
		// without Health. A bullet that touched the sensor first used to vanish there without damage, while the same
		// physics step still pushed the ship: "the shot hit but only knocked me back". Only the body takes the hit.
		if (collider.isTrigger && !collider.TryGetComponent<IDamageable>(out _) && collider.GetComponentInParent<ShipNetwork>() != null) return;
		// Protected (just spawned) ships let bullets fly straight through.
		if (collider.TryGetComponent<IDamageable>(out var protectedTarget) && protectedTarget is Health health && health.IsProtected) return;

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
