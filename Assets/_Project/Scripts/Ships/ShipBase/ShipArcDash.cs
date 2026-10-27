using Abilities;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public struct ArcDashAbilityArgs : IAbilityArgs {
	public Vector2 pivot;
	public ArcDashDirection direction;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter {
		serializer.SerializeValue(ref pivot);
		serializer.SerializeValue(ref direction);
	}

	public ArcDashAbilityArgs(Vector2 pivot, ArcDashDirection direction) {
		this.pivot = pivot;
		this.direction = direction;
	}

}

public enum ArcDashDirection {
	CounterClockwise = 1,
	Clockwise = -1
}

public class ShipArcDash : AbilityBase<ArcDashAbilityArgs> {
	[Header("Dash Settings")]
	[SerializeField] private TriggerForwarder2D triggerForwarder;

	private Rigidbody2D rb;
	private ShipStatsSO stats;

	private Vector2 pivot;
	private float radius;
	private float currentAngle;
	private ArcDashDirection direction;

	public override void Init(ShipController player, ShipNetwork network) {
		base.Init(player, network);
		rb = player.rb;
		stats = player.stats;
		duration = stats.arcDashDuration;
		cooldown = stats.arcDashCooldown;

		triggerForwarder.OnTriggerEnter2DEvent += OnDashCollision;
	}

	private void InitArgs(ArcDashAbilityArgs args) {
		pivot = args.pivot;
		Vector2 serverPos = rb.position;
		radius = Vector2.Distance(serverPos, pivot);
		Vector2 fromPivot = (serverPos - pivot).normalized;
		currentAngle = Mathf.Atan2(fromPivot.y, fromPivot.x);
		direction = args.direction;
	}

	protected override bool ServerActivate(ArcDashAbilityArgs args) {
		if (!network.IsServer) return false;
		if (triggerForwarder.IsOnTrigger) return false;
		InitArgs(args);
		if (radius <= 0.2f) return false;

		PlayerSnapshot snapshot = owner.CaptureSnapshot();
		ArcDashActivateClientRpc(args, snapshot);

		return true;
	}

	[ClientRpc]
	public void ArcDashActivateClientRpc(ArcDashAbilityArgs args, PlayerSnapshot snapshot) {
		InitArgs(args);
		owner.SyncPlayerSnapshot(snapshot);
		ClientActivate();
		owner.cameraPivotHandler.SetCameraPivot(pivot);
	}

	protected override bool ServerDeactivate() {
		if (!network.IsServer) return false;

		PlayerSnapshot snapshot = owner.CaptureSnapshot();
		ArcDashDeactivateClientRpc(snapshot);

		return true;
	}

	[ClientRpc]
	public void ArcDashDeactivateClientRpc(PlayerSnapshot snapshot) {
		owner.SyncPlayerSnapshot(snapshot);
		rb.linearVelocity = Vector3.zero;
		ClientDeactivate();
		owner.cameraPivotHandler.ResetCameraPivot();
	}

	[ServerRpc]
	public void ServerTryActivateServerRpc(ArcDashAbilityArgs args) {
		ServerTryActivate(args);
	}

	[ServerRpc]
	public void ServerTryDeactivateServerRpc() {
		ServerTryDeactivate();
	}

	// Lets the owner flip the orbit direction while the dash is running.
	[ServerRpc]
	public void SetDirectionServerRpc(ArcDashDirection newDirection) {
		if (!isActive) return;
		SetDirectionClientRpc(newDirection);
	}

	[ClientRpc]
	private void SetDirectionClientRpc(ArcDashDirection newDirection) {
		direction = newDirection;
	}

	public void FixedTick() {
		if (!isActive) return;

		float angularSpeed = stats.arcDashSpeed / radius; // v = r * ω  =>  ω = v / r (rad/s)
		float deltaAngle = angularSpeed * Time.fixedDeltaTime * (int)direction;

		currentAngle += deltaAngle;

		Vector2 newPos = pivot + new Vector2(Mathf.Cos(currentAngle), Mathf.Sin(currentAngle)) * radius;

		rb.MovePosition(newPos);
		rb.angularVelocity = 0f;
	}

	private void OnDashCollision(Collider2D collider) {
		if (!isActive) return;
		if (!network.IsServer) return;
		//Debug.Log("Arc Dash Collision with " + collider.name);

		if (collider.TryGetComponent<IDamageable>(out var damageable)) {
			damageable.TakeDamage(1, OwnerClientId);
		}

		ServerDeactivate();
	}
}
