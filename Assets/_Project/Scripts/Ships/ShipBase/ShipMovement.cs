using Unity.Netcode;
using UnityEngine;
using Utilities.Screen;

public class ShipMovement : MonoBehaviour {
	private ShipController player;
	private Rigidbody2D rb;
	private ShipStatsSO stats;

	private Vector2 lookDir;

	public void Init(ShipController player) {
		this.player = player;
		this.rb = player.rb;
		this.stats = player.stats;
	}

	[ServerRpc]
	public void SetLookDirectionServerRpc(Vector3 direction) {
		if (direction.sqrMagnitude < 0.001f) return;
		lookDir = direction.normalized;
		rb.angularVelocity = 0f;
	}

	public void Tick() {
		Rotate();
	}

	private void Rotate() {
		float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
		rb.rotation = angle;
		rb.angularVelocity = 0f;
	}

	public void ApplyRecoil(Vector3 direction) {
		rb.AddForce(direction * -stats.recoilForce, ForceMode2D.Impulse);
		rb.angularVelocity = 0f;
	}
}
