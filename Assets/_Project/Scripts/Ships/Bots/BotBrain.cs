using Unity.Netcode;
using UnityEngine;

// Flies an AI pilot on the host. It drives the ship through the same server calls a player's input uses
// (look direction, shoot, ArcDash, use item), so bots follow every rule of the game. Ships only move by recoil,
// so a bot moves by shooting away from where it wants to go, and brakes by shooting toward walls it is about to hit.
public class BotBrain : MonoBehaviour {
	private const float DashRange = 7f;
	private const float BulletSpeed = 20f;
	private const float AimTolerance = 14f;     // degrees between the ship's nose and the shot direction
	private const float WallLookAhead = 3f;

	// Reaction speed, accuracy and aggression for the level chosen by the host.
	private BotProfile profile;

	private ShipNetwork self;
	private ShipController ship;
	private ShipPowerUpInventory inventory;

	private ContactFilter2D solidFilter;
	private readonly RaycastHit2D[] hits = new RaycastHit2D[8];

	private float nextThinkAt;
	private float nextShotAt;
	private float nextItemAt;
	private float dashEndsAt;
	private bool dashing;
	private float aimError;

	// A shot waits until the nose points the right way, because bullets leave from the nose.
	private bool hasPendingShot;
	private Vector2 pendingShotTarget;
	private Vector2 lookDirection = Vector2.up;

	private void Awake() {
		self = GetComponent<ShipNetwork>();
		ship = GetComponent<ShipController>();
		inventory = GetComponent<ShipPowerUpInventory>();
		solidFilter = new ContactFilter2D { useTriggers = false };
		profile = Bots.Profile(Bots.Level);

		// A short pause after spawning so bots do not all fire on the first frame.
		nextShotAt = Time.time + Random.Range(0.8f, 1.6f);
		nextItemAt = Time.time + 1f;
	}

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsServer || self == null || !self.IsSpawned) return;
		if (MatchManager.Instance == null || !MatchManager.Instance.IsPlaying) return;
		if (ship.health == null || ship.health.IsDead || ship.rb == null) return;

		if (dashing && Time.time >= dashEndsAt) {
			ship.abilities.arcDash.ServerTryDeactivateServerRpc();
			dashing = false;
		}

		if (Time.time >= nextThinkAt) {
			nextThinkAt = Time.time + profile.thinkInterval;
			Think();
		}

		ship.movement.SetLookDirectionServerRpc(lookDirection);
		TryFirePendingShot();
	}

	// ---- Decisions --------------------------------------------------------------------------------------------

	private void Think() {
		Vector2 position = ship.rb.position;
		Vector2 velocity = ship.rb.linearVelocity;
		ShipNetwork enemy = FindNearestEnemy(position, out float distance);
		bool canSee = enemy != null && HasLineOfSight(position, enemy.transform.position);
		int ammo = ship.combat.Ammo.Value;

		aimError = Random.Range(-profile.aimError, profile.aimError);

		// Rounds mode: as a pilot, just run. FIRE pushes a pilot toward where it aims, so aim away from the threat.
		if (ship.health.IsPilot.Value) {
			Vector2 away = enemy != null ? (position - (Vector2)enemy.transform.position).normalized : Random.insideUnitCircle.normalized;
			if (WallAhead(position, away, 4f)) away = Rotate(away, Random.value < 0.5f ? 90f : -90f);
			Aim(position + away * 4f, Time.time >= nextShotAt);
			return;
		}

		// 1. About to hit a wall: shoot at it, the recoil pushes the ship away.
		if (velocity.magnitude > 3f && WallAhead(position, velocity.normalized, WallLookAhead) && ammo > 0) {
			Aim(position + velocity.normalized * 4f, true);
		}
		// 2. Enemy in sight and in range: lead the target and fire.
		else if (canSee && distance < profile.engageRange) {
			Vector2 target = LeadTarget(enemy, position, distance);
			Aim(target, ammo > 0 && Time.time >= nextShotAt);
		}
		// 3. Otherwise travel: toward an item if the hand is empty, else toward the nearest enemy.
		else {
			Vector2 goal = PickGoal(position, enemy);
			Vector2 toGoal = Steer(position, goal);
			bool slow = Vector2.Dot(velocity, toGoal) < 4f;

			// Shooting away from the goal pushes the ship toward it; keep one bullet for a fight.
			if (slow && ammo >= 2 && Time.time >= nextShotAt) Aim(position - toGoal * 4f, true);
			else lookDirection = toGoal;
		}

		UseItem(enemy, distance, canSee);
		TryDash(enemy, distance, canSee, position);
	}

	private void Aim(Vector2 target, bool shoot) {
		Vector2 direction = (target - ship.rb.position).normalized;
		if (direction.sqrMagnitude < 0.01f) return;

		lookDirection = Rotate(direction, aimError);
		if (!shoot) return;

		hasPendingShot = true;
		pendingShotTarget = ship.rb.position + lookDirection * 10f;
	}

	private void TryFirePendingShot() {
		if (!hasPendingShot || Time.time < nextShotAt) return;
		if (ship.combat.Ammo.Value <= 0) {
			hasPendingShot = false;
			return;
		}

		float angle = Vector2.Angle(transform.up, lookDirection);
		if (angle > AimTolerance) return;

		ship.combat.ShootServerRpc(pendingShotTarget);
		hasPendingShot = false;
		nextShotAt = Time.time + Random.Range(profile.shotDelayMin, profile.shotDelayMax);
	}

	private void UseItem(ShipNetwork enemy, float distance, bool canSee) {
		if (inventory == null || Time.time < nextItemAt) return;

		PowerUpType held = inventory.Held;
		if (held == PowerUpType.None) return;

		bool aimed = canSee && Vector2.Angle(transform.up, (Vector2)enemy.transform.position - ship.rb.position) < AimTolerance;
		bool use = held switch {
			PowerUpType.Repair => ship.health.CurrentHealth.Value < ship.health.MaxHealth,
			PowerUpType.Shield => !ship.health.HasShield.Value && canSee && distance < 16f,
			PowerUpType.Missile => canSee && distance < 25f && aimed,
			PowerUpType.Lazer => aimed && distance < 28f,
			PowerUpType.Mine => enemy != null && distance < 8f,
			PowerUpType.Clone => enemy != null && distance < 14f && ship.health.CurrentHealth.Value <= 1,
			_ => true // unknown items: just use them so the hand frees up
		};
		if (!use) return;

		inventory.TryConsumePowerUpServerRpc();
		nextItemAt = Time.time + profile.itemDelay;
	}

	// An ArcDash whose circle passes through the enemy. The circle is as big as a player's (centre halfway
	// between the ships was at most DashRange / 2 across, so bots spun in tiny loops): the centre sits on the
	// line halfway between the two ships, off to the side the orbit turns towards, so the bot sweeps into the enemy.
	private const float DashRadius = 5f; // the same as a player's joystick dash (ShipInputHandler.JoystickDashRadius)

	private void TryDash(ShipNetwork enemy, float distance, bool canSee, Vector2 position) {
		ShipArcDash arcDash = ship.abilities.arcDash;
		if (dashing || !canSee || distance > DashRange || arcDash.IsActive || !arcDash.CanStart) return;
		if (Random.value > profile.dashChance) return;

		ArcDashDirection direction = Random.value < 0.5f ? ArcDashDirection.Clockwise : ArcDashDirection.CounterClockwise;
		Vector2 toEnemy = (Vector2)enemy.transform.position - position;
		Vector2 forward = toEnemy.sqrMagnitude > 0.0001f ? toEnemy.normalized : (Vector2)transform.up;
		Vector2 left = new Vector2(-forward.y, forward.x);
		float half = distance / 2f;
		float offset = Mathf.Sqrt(Mathf.Max(0f, DashRadius * DashRadius - half * half));
		// Counter-clockwise orbits turn left, so their centre is on the left; clockwise ones on the right.
		Vector2 pivot = position + forward * half + left * offset * (direction == ArcDashDirection.CounterClockwise ? 1f : -1f);
		arcDash.ServerTryActivateServerRpc(new ArcDashAbilityArgs(pivot, direction));
		dashing = true;
		dashEndsAt = Time.time + 0.8f;
	}

	// ---- Sensing ----------------------------------------------------------------------------------------------

	private ShipNetwork FindNearestEnemy(Vector2 position, out float distance) {
		ShipNetwork best = null;
		distance = float.MaxValue;

		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			if (playerId == self.PlayerId) continue;

			ShipNetwork other = MatchManager.Instance.GetPlayer(playerId);
			if (other == null || !other.IsSpawned) continue;

			float d = Vector2.Distance(position, other.transform.position);
			if (d < distance) {
				distance = d;
				best = other;
			}
		}
		return best;
	}

	private Vector2 LeadTarget(ShipNetwork enemy, Vector2 position, float distance) {
		Vector2 target = enemy.transform.position;
		ShipController controller = enemy.GetComponent<ShipController>();
		if (controller != null && controller.rb != null) {
			float travelTime = distance / BulletSpeed;
			target += controller.rb.linearVelocity * travelTime * profile.leadFactor;
		}
		return target;
	}

	private Vector2 PickGoal(Vector2 position, ShipNetwork enemy) {
		if (inventory != null && inventory.Held == PowerUpType.None && ItemSystem.Instance != null
			&& ItemSystem.Instance.TryGetNearestPickup(position, out Vector2 pickup)) {
			return pickup;
		}
		return enemy != null ? (Vector2)enemy.transform.position : Vector2.zero;
	}

	// Heads straight for the goal when the way is clear, otherwise tries a few angles around the wall.
	private Vector2 Steer(Vector2 position, Vector2 goal) {
		Vector2 straight = (goal - position).normalized;
		if (straight.sqrMagnitude < 0.01f) return Vector2.up;
		if (HasLineOfSight(position, goal)) return straight;

		float[] angles = { 35f, -35f, 70f, -70f, 110f, -110f };
		foreach (float angle in angles) {
			Vector2 candidate = Rotate(straight, angle);
			if (!WallAhead(position, candidate, 5f)) return candidate;
		}
		return straight;
	}

	private bool HasLineOfSight(Vector2 from, Vector2 to) {
		int count = Physics2D.Linecast(from, to, solidFilter, hits);
		for (int i = 0; i < count; i++) {
			if (!IsIgnored(hits[i].collider)) return false;
		}
		return true;
	}

	private bool WallAhead(Vector2 from, Vector2 direction, float distance) {
		int count = Physics2D.Raycast(from, direction, solidFilter, hits, distance);
		for (int i = 0; i < count; i++) {
			if (!IsIgnored(hits[i].collider)) return true;
		}
		return false;
	}

	// Ships, bullets and decoys never block the view; only walls and crates do.
	private static bool IsIgnored(Collider2D collider) {
		return collider == null
			|| collider.GetComponentInParent<ShipNetwork>() != null
			|| collider.GetComponentInParent<ProjectileBase>() != null
			|| collider.GetComponentInParent<DecoyBody>() != null;
	}

	private static Vector2 Rotate(Vector2 vector, float degrees) {
		float radians = degrees * Mathf.Deg2Rad;
		float cos = Mathf.Cos(radians);
		float sin = Mathf.Sin(radians);
		return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
	}
}
