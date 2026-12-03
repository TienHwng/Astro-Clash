using Unity.Netcode;
using UnityEngine;

// Flies an AI pilot on the host. It drives the ship through the same server calls a player's input uses
// (look direction, shoot, ArcDash, use item), so bots follow every rule of the game. Ships only move by recoil,
// so a bot moves by shooting away from where it wants to go, and brakes by shooting toward walls it is about to hit.
// What the bot is doing, chosen anew at every decision (FR-21, state diagram ST-1). The states share one decision
// function, checked in this order: Evade (a bullet is about to hit) > Reload (no ammo) > Attack (enemy in sight and
// range) > Collect (empty hand and a pickup on the map) > Chase (head for the nearest enemy) > Roam (nothing to do).
public enum BotState : byte { Roam, Chase, Attack, Evade, Collect, Reload }

public class BotBrain : MonoBehaviour {
	private const float DashRange = 7f;
	private const float DangerTime = 0.6f;      // seconds ahead a bot looks at incoming bullets
	private const float DangerRadius = 1.2f;    // a bullet passing closer than this would hit
	private const float DodgeDistance = 6f;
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

	// Every bullet is judged once: the bot either notices it (dodge chance of its level) or not.
	private readonly System.Collections.Generic.HashSet<ProjectileBase> judgedBullets = new System.Collections.Generic.HashSet<ProjectileBase>();

	public BotState State { get; private set; } = BotState.Roam;

	// Bot states written under their names on the host. On in the editor and in development builds.
	public static bool ShowStates => Debug.isDebugBuild;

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

		// Evade: a bullet the bot noticed is about to hit, so get out of its path first.
		if (!ship.health.IsPilot.Value && TryEvade(position, ammo)) {
			State = BotState.Evade;
			return;
		}

		// Classic mode: as a pilot, just run. FIRE pushes a pilot toward where it aims, so aim away from the threat.
		if (ship.health.IsPilot.Value) {
			Vector2 away = enemy != null ? (position - (Vector2)enemy.transform.position).normalized : Random.insideUnitCircle.normalized;
			if (WallAhead(position, away, 4f)) away = Rotate(away, Random.value < 0.5f ? 90f : -90f);
			Aim(position + away * 4f, Time.time >= nextShotAt);
			return;
		}

		// 1. About to hit a wall: shoot at it, the recoil pushes the ship away.
		if (velocity.magnitude > 3f && WallAhead(position, velocity.normalized, WallLookAhead) && ammo > 0) {
			State = BotState.Roam;
			Aim(position + velocity.normalized * 4f, true);
		}
		// 2. Enemy in sight and in range: lead the target and fire.
		else if (canSee && distance < profile.engageRange) {
			Vector2 target = LeadTarget(enemy, position, distance);
			State = ammo > 0 ? BotState.Attack : BotState.Reload;
			Aim(target, ammo > 0 && Time.time >= nextShotAt);
		}
		// 3. Otherwise travel: toward an item if the hand is empty, else toward the nearest enemy.
		else {
			Vector2 goal = PickGoal(position, enemy, out bool goingForItem);
			State = ammo == 0 ? BotState.Reload : goingForItem ? BotState.Collect : enemy != null ? BotState.Chase : BotState.Roam;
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
			PowerUpType.Shockwave => enemy != null && distance < ItemSystem.ShockwaveDamageRadius + 0.5f,
			PowerUpType.SpreadShot => aimed && distance < 12f,
			PowerUpType.BlackHole => aimed && distance < 12f,
			_ => true // unknown items: just use them so the hand frees up
		};
		if (!use) return;

		inventory.TryConsumePowerUpServerRpc();
		nextItemAt = Time.time + profile.itemDelay;
	}

	// A straight dash at the enemy, to ram it.
	private void TryDash(ShipNetwork enemy, float distance, bool canSee, Vector2 position) {
		ShipArcDash arcDash = ship.abilities.arcDash;
		if (dashing || !canSee || distance > DashRange || arcDash.IsActive || !arcDash.CanStart) return;
		if (Random.value > profile.dashChance) return;

		Vector2 pivot = enemy.transform.position;
		ArcDashDirection direction = ArcDashDirection.CounterClockwise; // unused by straight dashes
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

	private Vector2 PickGoal(Vector2 position, ShipNetwork enemy, out bool goingForItem) {
		goingForItem = false;
		if (inventory != null && inventory.Held == PowerUpType.None && ItemSystem.Instance != null
			&& ItemSystem.Instance.TryGetNearestPickup(position, out Vector2 pickup)) {
			goingForItem = true;
			return pickup;
		}
		return enemy != null ? (Vector2)enemy.transform.position : Vector2.zero;
	}

	// ---- Evade ------------------------------------------------------------------------------------------------

	// Looks for an enemy bullet that will pass within DangerRadius in the next DangerTime seconds. A bullet is noticed
	// with the level's dodge chance (Easy 20%, Normal 50%, Hard 85%), decided once per bullet. When one is noticed,
	// the bot moves sideways out of its path: a dash if it has stamina, otherwise a shot the other way (recoil).
	private bool TryEvade(Vector2 position, int ammo) {
		judgedBullets.RemoveWhere(b => b == null || !b.IsSpawned);

		foreach (ProjectileBase bullet in ProjectileBase.Active) {
			if (bullet == null || !bullet.IsSpawned || bullet.OwnerId == self.PlayerId) continue;

			Vector2 velocity = bullet.Velocity;
			float speedSq = velocity.sqrMagnitude;
			if (speedSq < 1f) continue;

			Vector2 toMe = position - (Vector2)bullet.transform.position;
			float t = Vector2.Dot(toMe, velocity) / speedSq;          // time of closest approach
			if (t < 0f || t > DangerTime) continue;
			Vector2 miss = toMe - velocity * t;                          // where the bullet passes, seen from the bot
			if (miss.magnitude > DangerRadius) continue;

			if (!judgedBullets.Add(bullet)) continue;                    // already judged: noticed or missed once
			if (Random.value > profile.dodgeChance) continue;

			// Step to the side the bullet is already passing on; if that side is walled, take the other one.
			Vector2 side = miss.sqrMagnitude > 0.0001f ? miss.normalized : Rotate(velocity.normalized, 90f);
			if (WallAhead(position, side, DodgeDistance * 0.5f)) side = -side;

			ShipArcDash arcDash = ship.abilities.arcDash;
			if (!dashing && !arcDash.IsActive && arcDash.CanStart) {
				arcDash.ServerTryActivateServerRpc(new ArcDashAbilityArgs(position + side * DodgeDistance, ArcDashDirection.CounterClockwise));
				dashing = true;
				dashEndsAt = Time.time + 0.5f;
				return true;
			}
			if (ammo > 0) {
				Aim(position - side * 4f, true); // the recoil of a shot away from the side pushes the ship toward it
				return true;
			}
		}
		return false;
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
