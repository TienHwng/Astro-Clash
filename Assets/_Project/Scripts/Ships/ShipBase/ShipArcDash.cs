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
	private SpriteRenderer orbitRing;

	private const float InterruptKnockback = 6f;
	private float currentAngle;
	private ArcDashDirection direction;

	public override void Init(ShipController player, ShipNetwork network) {
		base.Init(player, network);
		rb = player.rb;
		stats = player.stats;
		duration = stats.arcDashDuration;
		cooldown = stats.arcDashCooldown;

		triggerForwarder.OnTriggerEnter2DEvent += OnDashCollision;
		CreateOrbitRing();
	}

	// A faint dashed circle showing the orbit while the dash runs, so both players can read where it goes.
	private void CreateOrbitRing() {
		if (orbitRing != null) return;
		GameObject go = new GameObject("ArcDashOrbit");
		orbitRing = go.AddComponent<SpriteRenderer>();
		orbitRing.sprite = OrbitRingSprite.Get();
		orbitRing.sortingOrder = -30;
		orbitRing.enabled = false;
	}

	public override void OnDestroy() {
		base.OnDestroy();
		if (orbitRing != null) Destroy(orbitRing.gameObject);
	}

	private void LateUpdate() {
		if (orbitRing == null) return;
		orbitRing.enabled = isActive && radius > 0.2f;
		if (!orbitRing.enabled) return;

		orbitRing.transform.position = new Vector3(pivot.x, pivot.y, 0f);
		orbitRing.transform.localScale = Vector3.one * (radius * 2f / OrbitRingSprite.WorldDiameter);
		// Yours in cyan, everyone else's in red, a little transparent so it does not hide the arena.
		bool mine = network != null && network.IsOwner && !network.IsBot;
		Color color = mine ? PixelUI.Cyan : PixelUI.Red;
		color.a = 0.55f;
		orbitRing.color = color;
	}

	// Server only: a hit while dashing stops the dash and knocks the ship back, so a dash can be answered.
	public void ServerInterrupt() {
		if (!network.IsServer || !isActive) return;

		Vector2 knock = rb.linearVelocity.sqrMagnitude > 0.01f ? -rb.linearVelocity.normalized : -(Vector2)transform.up;
		ServerDeactivate();
		InterruptKnockbackClientRpc(knock);
	}

	[ClientRpc]
	private void InterruptKnockbackClientRpc(Vector2 direction) {
		rb.AddForce(direction * InterruptKnockback, ForceMode2D.Impulse);
		GameEffects.HitSparks(rb.position);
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
		if (MatchManager.Instance != null && MatchManager.Instance.IsCountingDown) return false;
		if (owner.health != null && owner.health.IsPilot.Value) return false; // pilots cannot dash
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
		if (network != null && network.IsOwner && !network.IsBot) Haptics.Play(Haptics.Strength.Light);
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
			damageable.TakeDamage(1, network != null ? network.PlayerId : OwnerClientId);
		}

		ServerDeactivate();
	}
}
