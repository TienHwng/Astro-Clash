using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody2D))]
public class MissileBullet : ProjectileBase {
	[Header("Missile Bullet")]
	[SerializeField] private float rotateSpeed = 200f;
	[SerializeField] private float targetSearchRadius = 15f;
	[SerializeField] private LayerMask targetLayer;

	private Transform target;

	public override void Init(Vector2 dir, ulong ownerId) {
		base.Init(dir, ownerId);
		transform.up = direction;
	}

	protected override void ApplyMovement() {
		base.ApplyMovement();

	}
}
