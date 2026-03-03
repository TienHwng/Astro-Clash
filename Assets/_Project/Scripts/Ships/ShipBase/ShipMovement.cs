using Unity.Netcode;
using UnityEngine;
using Utilities.Screen;

public class ShipMovement : NetworkBehaviour {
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
	public void SetLookDirectionServerRpc(Vector2 direction) {
		lookDir = direction.normalized;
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
