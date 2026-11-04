using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody2D))]
public class MissileBullet : ProjectileBase {
	MissileStatsSO stats;

	private Transform target;

	public override void Init(Vector2 dir, ulong ownerId) {
		base.Init(dir, ownerId);
		transform.up = direction;
	}

	protected override void ApplyMovement() {
		if (rb != null) {
			rb.linearVelocity = direction * speed;
		}
		findTarget();
	}
	private void findTarget() {
		Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, stats.targetSearchRadius, stats.targetLayer);
		float closestDistance = Mathf.Infinity;
		foreach (var hit in hits) {
			if (hit.TryGetComponent<ShipNetwork>(out var ship)) {
				float distance = Vector2.Distance(transform.position, hit.transform.position);
				if (distance < closestDistance) {
					closestDistance = distance;
					target = hit.transform;
				}
			}
		}
	}
	private void FixedUpdate() {
		if (target != null) {
			Vector2 directionToTarget = (target.position - transform.position).normalized;
			float angle = Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg - 90f;
			Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, stats.rotateSpeed * Time.fixedDeltaTime);
			direction = transform.up;
			rb.linearVelocity = direction * speed;
		}
	}
}
