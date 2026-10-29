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

	// Dash stamina instead of a fixed cooldown: a short dash uses a little of the bar, a long one most of it.
	// Starting costs a small chunk (so tapping cannot chain endless dashes), holding drains the rest, and a full
	// bar lasts exactly arcDashDuration. The bar refills from empty in arcDashCooldown seconds.
	// Every machine runs the same numbers from the start/stop RPCs, so the HUD needs nothing extra over the network;
	// only the host's value decides whether a dash may start.
	public const float MinEnergyToStart = 0.2f;
	private const float StartCost = 0.1f;

	// 0 = empty, 1 = full.
	public float Energy { get; private set; } = 1f;
	public bool CanStart => Energy >= MinEnergyToStart;

	private bool endSent;
	private CircleCollider2D hull;

	// Each dash eases in: RampStartSpeed of full speed at the start, full speed after RampSeconds.
	private const float RampSeconds = 0.25f;
	private const float RampStartSpeed = 0.4f;
	private float activatedAt;

	public override void Init(ShipController player, ShipNetwork network) {
		base.Init(player, network);
		rb = player.rb;
		foreach (CircleCollider2D circle in rb.GetComponents<CircleCollider2D>()) {
			if (!circle.isTrigger) hull = circle;
		}
		stats = player.stats;
		duration = stats.arcDashDuration;
		cooldown = 0f; // the stamina bar decides when a dash may start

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

	private void Update() {
		if (stats == null) return;

		if (isActive) {
			Energy = Mathf.Max(0f, Energy - (1f - StartCost) / Mathf.Max(0.05f, stats.arcDashDuration) * Time.deltaTime);
			// Out of stamina: the host ends the dash, once.
			if (Energy <= 0f && network != null && network.IsServer && !endSent) {
				endSent = true;
				ServerDeactivate();
			}
		} else {
			Energy = Mathf.Min(1f, Energy + Time.deltaTime / Mathf.Max(0.05f, stats.arcDashCooldown));
		}
	}

	public override void ClientActivate() {
		base.ClientActivate();
		Energy = Mathf.Max(0f, Energy - StartCost);
		endSent = false;
		activatedAt = Time.time;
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
		if (!CanStart) return false;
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

		// Starts slower and builds up to full speed, so the player sees where the dash is going and can let go.
		float ramp = Mathf.Clamp01((Time.time - activatedAt) / RampSeconds);
		float speed = stats.arcDashSpeed * Mathf.Lerp(RampStartSpeed, 1f, ramp);
		float angularSpeed = speed / radius; // v = r * ω  =>  ω = v / r (rad/s)
		float deltaAngle = angularSpeed * Time.fixedDeltaTime * (int)direction;

		currentAngle += deltaAngle;

		Vector2 newPos = pivot + new Vector2(Mathf.Cos(currentAngle), Mathf.Sin(currentAngle)) * radius;

		// MovePosition places the ship without asking physics, so a circle through a wall block would put the
		// ship inside it. Stop at the wall instead; the host ends the dash and every screen keeps the ship outside.
		if (HitsWall(rb.position, newPos)) {
			currentAngle -= deltaAngle;
			if (network != null && network.IsServer && !endSent) {
				endSent = true;
				ServerDeactivate();
			}
			return;
		}

		rb.MovePosition(newPos);
		rb.angularVelocity = 0f;
	}

	// Walls, pillars and arena fences (solid, not moving) between two points, for a ship of this hull size.
	private bool HitsWall(Vector2 from, Vector2 to) {
		if (hull == null) return false;
		Vector2 move = to - from;
		float distance = move.magnitude;
		if (distance < 0.0001f) return false;

		float hullRadius = hull.radius * Mathf.Max(Mathf.Abs(hull.transform.lossyScale.x), Mathf.Abs(hull.transform.lossyScale.y));
		foreach (RaycastHit2D hit in Physics2D.CircleCastAll(from, hullRadius * 0.9f, move / distance, distance)) {
			Collider2D other = hit.collider;
			if (other == null || other.isTrigger) continue;
			Rigidbody2D body = other.attachedRigidbody;
			if (body != null && body.bodyType != RigidbodyType2D.Static) continue; // ships, bullets, pickups
			return true;
		}
		return false;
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
