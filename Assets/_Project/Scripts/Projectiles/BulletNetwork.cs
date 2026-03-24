using System.Collections;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Rigidbody2D))]
public class BulletNetwork : ProjectileBase {
	[SerializeField] private BulletStatsSO stats;
	protected override void Awake() {
		base.Awake();
		if (stats != null) {
			lifetime = stats.lifetime;
			damageAmount = stats.damageAmount;
		}
	}
}
