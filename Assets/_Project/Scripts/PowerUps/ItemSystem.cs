using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Tilemaps;

// Pickups scattered over the map and everything the items create: homing missiles, laser beams, black holes,
// shockwaves, spread shots (and the older mines and decoys, no longer placed on the map).
// The host owns all of the logic: it places pickups, notices when a ship touches one, and runs the items.
// Everything is sent to the other players as one small "ItemState" message, and every machine draws it with
// plain sprites, so there are no extra network prefabs to set up.
public class ItemSystem : MonoBehaviour {
	private const string StateMessageName = "ItemState";
	private const string SoundMessageName = "ItemSound";

	private const int PickupSpotCount = 8;
	private const float PickupRadius = 0.9f;
	private const float PickupRespawnSeconds = 12f;

	// Balance: the missile homes in, so it is tuned to be dodgeable. It flies straight for a moment, turns slowly,
	// only chases targets in front of it, and gives up after a few seconds.
	private const float MissileSpeed = 12f;
	private const float MissileTurnRate = 120f;   // degrees per second
	private const float MissileLifetime = 3.2f;
	private const float MissileStraightSeconds = 0.35f;
	private const float MissileSeekAngle = 60f;   // degrees either side of the nose
	private const float MissileHitRadius = 0.6f;
	private const float MissileWallRadius = 0.2f;
	public const float MissileSearchRange = 18f;
	public const int MissileDamage = 1;

	public const float LaserRange = 200f; // across the whole map; the beam still stops at the first wall
	// A little wider than the ship, so a beam that grazes a ship still counts.
	public const float LaserHitRadius = 1.1f;
	private const float LaserShowSeconds = 0.2f;
	public const int LaserDamage = 1;

	public const float MineArmSeconds = 1f;
	private const float MineLifetime = 25f;
	// Mines are big and easy to see (five times their old size). A ship touching one sets it off, and the blast
	// hurts every enemy ship within MineBlastRadius; the explosion is drawn twice the size of a missile's.
	private const float MineViewScale = 6.25f;
	private const float MineTriggerRadius = 2.6f;
	private const float MineBlastRadius = 2.6f;
	private const float MineExplosionScale = 2f;
	public const int MineDamage = 1;

	// Shockwave: knocks enemy ships away and wipes out their bullets and missiles nearby; ships right next to you
	// (reachable with a dash) also take damage.
	public const float ShockwaveRadius = 5f;
	public const float ShockwaveDamageRadius = 2.2f;
	public const int ShockwaveDamage = 1;
	private const float ShockwavePush = 16f;

	// Spread shot: a fan of bullets (no ammo used) with a big kick backwards.
	public const int SpreadBullets = 5;
	private const float SpreadFanDegrees = 48f;
	private const float SpreadRecoil = 3f;   // times a normal shot's recoil
	private const float SpreadAimRange = 12f;

	// Black hole: thrown ahead, it pulls enemy ships in for a few seconds and hurts each one that reaches the core.
	public const float BlackHoleSeconds = 3f;
	public const float BlackHolePullRadius = 7f;
	public const float BlackHolePull = 26f;     // speed gained per second at the centre
	public const float BlackHoleCoreRadius = 1f;
	public const int BlackHoleDamage = 1;
	private const float BlackHoleThrowDistance = 7f;
	private const float BlackHoleSyncSeconds = 0.3f;

	public const float DecoyLifetime = 8f;
	private const float DecoyRadius = 0.4f;

	private const float SendInterval = 1f / 15f;
	private const float KeepAliveInterval = 1f;
	private const int MaxEntries = 64;

	public static ItemSystem Instance { get; private set; }

	// Items fired the way the ship faces; the POWER button aims these like a joystick.
	public static bool IsAimed(PowerUpType type) =>
		type == PowerUpType.Lazer || type == PowerUpType.Missile || type == PowerUpType.SpreadShot || type == PowerUpType.BlackHole;

	// How long the POWER aim line is for an aimed item.
	public static float AimRange(PowerUpType type) => type switch {
		PowerUpType.Lazer => LaserRange,
		PowerUpType.SpreadShot => SpreadAimRange,
		PowerUpType.BlackHole => BlackHoleThrowDistance,
		_ => MissileSearchRange
	};

	// The item in the local player's hand, for the POWER button.
	public static PowerUpType GetLocalHeld() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return PowerUpType.None;

		return nm.LocalClient.PlayerObject.TryGetComponent(out ShipPowerUpInventory inventory) ? inventory.Held : PowerUpType.None;
	}

	// ---- Server state ------------------------------------------------------------------------------------------

	private class Pickup {
		public ushort id;
		public Vector2 position;
		public PowerUpType type;
		public bool active;
		public float respawnAt;
	}

	private class Missile {
		public ushort id;
		public Vector2 position;
		public Vector2 direction;
		public ulong ownerId;
		public float age;
	}

	private class Mine {
		public ushort id;
		public Vector2 position;
		public ulong ownerId;
		public float armedAt;
		public float expireAt;
	}

	private class Decoy {
		public ushort id;
		public ulong ownerId;
		public Vector2 position;
		public float angle;
		public byte skin;
		public float expireAt;
		public GameObject body;
	}

	private class BlackHole {
		public ushort id;
		public ulong ownerId;
		public Vector2 position;
		public float expireAt;
		public float nextSyncAt;
		public readonly HashSet<ulong> hurt = new HashSet<ulong>();
	}

	private class Beam {
		public ushort id;
		public Vector2 start;
		public Vector2 end;
		public float expireAt;
	}

	private readonly List<Pickup> pickups = new List<Pickup>();
	private readonly List<Missile> missiles = new List<Missile>();
	private readonly List<Mine> mines = new List<Mine>();
	private readonly List<Decoy> decoys = new List<Decoy>();
	private readonly List<Beam> beams = new List<Beam>();
	private readonly List<BlackHole> blackHoles = new List<BlackHole>();
	private readonly Dictionary<ushort, BlackHoleView> blackHoleViews = new Dictionary<ushort, BlackHoleView>();
	private readonly Collider2D[] overlapBuffer = new Collider2D[8];
	private readonly RaycastHit2D[] rayBuffer = new RaycastHit2D[16];
	private ContactFilter2D solidFilter;
	private List<Vector2> spots;
	private ushort nextEntityId;
	private bool dirty;
	private float nextSendAt;
	private float nextKeepAliveAt;

	// ---- View state (every machine) ----------------------------------------------------------------------------

	private class View {
		public GameObject go;
		public Vector3 target;
		public float baseY;

		// Pickups only: while taken, the spot shows a dim icon and a ring that fills until it comes back.
		public bool waiting;
		public float waitLeft;
		public float waitReceivedAt;
		public SpriteRenderer ring;
	}

	private static Sprite[] ringSprites;

	private readonly Dictionary<ushort, View> pickupViews = new Dictionary<ushort, View>();
	private readonly Dictionary<ushort, View> missileViews = new Dictionary<ushort, View>();
	private readonly Dictionary<ushort, View> mineViews = new Dictionary<ushort, View>();
	private readonly Dictionary<ushort, View> decoyViews = new Dictionary<ushort, View>();
	private readonly Dictionary<ushort, View> beamViews = new Dictionary<ushort, View>();
	private readonly List<ushort> staleIds = new List<ushort>();
	private CustomMessagingManager registeredMessaging;
	private Sprite puffSprite;
	private Sprite pixelSprite;

	private void Awake() {
		if (Instance != null && Instance != this) {
			Destroy(this);
			return;
		}
		Instance = this;

		solidFilter = new ContactFilter2D { useTriggers = false };
	}

	private void OnDestroy() {
		if (Instance == this) {
			Instance = null;
			DestroyDecoyBodies();
		}
		UnregisterHandler();
	}

	private void Update() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening) return;

		EnsureHandlerRegistered(nm);
		if (nm.IsServer) ServerTick(nm);

		AnimateViews();
	}

	// ---- Server: pickups ---------------------------------------------------------------------------------------

	public void ServerResetItems() {
		if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;

		ClearEntities();
		pickups.Clear();

		// Recomputed every match: the arena may be a different size.
		spots = FindPickupSpots();
		for (int i = 0; i < spots.Count; i++) {
			pickups.Add(new Pickup { id = nextEntityId++, position = spots[i], type = TypeForSpot(i), active = true });
		}
		dirty = true;
	}

	// Each spot always gives the same item, so players learn the map and fight over the good spots.
	// Spots 0 and 1 are the two nearest the middle of the map (the hard ones): missile and laser.
	// The rest hold the defensive and utility items.
	private static readonly PowerUpType[] EasySpotTypes = {
		PowerUpType.Shield, PowerUpType.Shockwave, PowerUpType.SpreadShot, PowerUpType.Repair, PowerUpType.BlackHole, PowerUpType.Shockwave
	};

	private static PowerUpType TypeForSpot(int index) {
		if (index == 0) return PowerUpType.Missile;
		if (index == 1) return PowerUpType.Lazer;

		PowerUpType type = EasySpotTypes[(index - 2) % EasySpotTypes.Length];
		// Rounds mode has a single hull point, so a repair kit would be useless there.
		if (type == PowerUpType.Repair && MatchRules.Mode == MatchMode.Rounds) type = PowerUpType.Shield;
		return type;
	}

	// Removes everything the items created, but keeps the pickups.
	private void ClearEntities() {
		missiles.Clear();
		mines.Clear();
		beams.Clear();
		blackHoles.Clear();
		DestroyDecoyBodies();
		decoys.Clear();
		dirty = true;
	}

	private void DestroyDecoyBodies() {
		foreach (Decoy decoy in decoys) {
			if (decoy.body != null) Destroy(decoy.body);
		}
	}


	// Picks open floor spread across the arena, away from walls and from the spawn points.
	private List<Vector2> FindPickupSpots() {
		List<Vector2> result = new List<Vector2>();

		Tilemap walls = null;
		foreach (Tilemap tilemap in FindObjectsByType<Tilemap>(FindObjectsSortMode.None)) {
			if (tilemap.name == "Wall") {
				walls = tilemap;
				break;
			}
		}
		if (walls == null || !MapDecorator.TryGetWallBounds(walls, out BoundsInt bounds)) return result;

		Vector3 min = walls.CellToWorld(bounds.min) + Vector3.one * 3f;
		Vector3 max = walls.CellToWorld(bounds.max) - Vector3.one * 3f;
		// Stay inside the arena fences when the arena is shrunk.
		Rect arena = ArenaBounds.Current;
		min = new Vector3(Mathf.Max(min.x, arena.xMin + 2f), Mathf.Max(min.y, arena.yMin + 2f), 0f);
		max = new Vector3(Mathf.Min(max.x, arena.xMax - 2f), Mathf.Min(max.y, arena.yMax - 2f), 0f);

		List<Vector2> candidates = new List<Vector2>();
		for (float x = min.x; x <= max.x; x += 2f) {
			for (float y = min.y; y <= max.y; y += 2f) {
				Vector2 point = new Vector2(x, y);
				if (!HitsSolid(point, 1.5f, out _)) candidates.Add(point);
			}
		}

		List<Vector2> occupied = new List<Vector2>();
		GameObject spawnRoot = GameObject.Find("SpawnPoints");
		if (spawnRoot != null) {
			foreach (Transform spawn in spawnRoot.transform) occupied.Add(ArenaBounds.ClampInside(spawn.position, 3f));
		}

		// The two hard spots first: the open floor closest to the middle of the arena (inside the central
		// chamber on Astro Station), at least a few tiles apart.
		Vector2 middle = ArenaBounds.Instance != null ? ArenaBounds.Current.center : Vector2.zero;
		candidates.Sort((a, b) => Vector2.Distance(a, middle).CompareTo(Vector2.Distance(b, middle)));
		for (int c = 0; c < candidates.Count && result.Count < 2; c++) {
			if (result.Count == 1 && Vector2.Distance(candidates[c], result[0]) < 6f) continue;
			result.Add(candidates[c]);
			occupied.Add(candidates[c]);
		}
		foreach (Vector2 hard in result) candidates.Remove(hard);

		// The rest by farthest-point sampling: each new spot is as far as possible from those already chosen and from the spawns.
		for (int i = result.Count; i < PickupSpotCount && candidates.Count > 0; i++) {
			int best = 0;
			float bestDistance = -1f;
			for (int c = 0; c < candidates.Count; c++) {
				float nearest = float.MaxValue;
				foreach (Vector2 other in occupied) nearest = Mathf.Min(nearest, Vector2.Distance(candidates[c], other));
				if (nearest > bestDistance) {
					bestDistance = nearest;
					best = c;
				}
			}
			result.Add(candidates[best]);
			occupied.Add(candidates[best]);
			candidates.RemoveAt(best);
		}
		return result;
	}

	private void ServerCollectPickups() {
		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			ShipNetwork ship = MatchManager.Instance.GetPlayer(playerId);
			if (ship == null || !ship.IsSpawned) continue;

			ShipPowerUpInventory inventory = ship.GetComponent<ShipPowerUpInventory>();
			if (inventory == null || inventory.Held != PowerUpType.None) continue;
			ShipController controller = ship.GetComponent<ShipController>();
			if (controller != null && controller.health != null && controller.health.IsPilot.Value) continue; // pilots cannot pick up

			foreach (Pickup pickup in pickups) {
				if (!pickup.active) continue;
				if (Vector2.Distance(pickup.position, ship.transform.position) > PickupRadius) continue;

				inventory.StorePowerUp(pickup.type);
				ServerPlayItemSoundFor(ship, ItemSfx.PickUp, pickup.position);
				pickup.active = false;
				pickup.respawnAt = Time.time + PickupRespawnSeconds;
				dirty = true;
				break;
			}
		}
	}

	private void ServerRespawnPickups() {
		foreach (Pickup pickup in pickups) {
			if (pickup.active || Time.time < pickup.respawnAt) continue;

			pickup.active = true; // same item as before: spots keep their type
			dirty = true;
		}
	}

	// Every machine: where the pickups currently shown on the map are, for the mini map.
	public void GetPickupPositions(List<Vector3> into) {
		into.Clear();
		foreach (View view in pickupViews.Values) {
			if (view.go != null && !view.waiting) into.Add(view.target);
		}
	}

	// Every machine: where the mines on the map are and whether each one is armed, for the mini map.
	public void GetMines(List<Vector3> positions, List<bool> armed) {
		positions.Clear();
		armed.Clear();
		foreach (View view in mineViews.Values) {
			if (view.go == null) continue;
			positions.Add(view.go.transform.position);
			armed.Add(view.baseY > 0.5f); // mine views keep their "armed" flag in baseY
		}
	}

	// Every machine: where each missile is and which way it flies, for the incoming-fire warnings.
	public void GetMissileHeadings(List<Vector3> positions, List<Vector2> headings) {
		positions.Clear();
		headings.Clear();
		foreach (View view in missileViews.Values) {
			if (view.go == null) continue;
			positions.Add(view.go.transform.position);
			headings.Add(view.go.transform.up * MissileSpeed);
		}
	}

	// Every machine: where the missiles currently in flight are, for the mini map.
	public void GetMissilePositions(List<Vector3> into) {
		into.Clear();
		foreach (View view in missileViews.Values) {
			if (view.go != null) into.Add(view.go.transform.position);
		}
	}

	// Server only: the closest pickup still lying on the map, for bots looking for items.
	public bool TryGetNearestPickup(Vector2 from, out Vector2 position) {
		position = Vector2.zero;
		float best = float.MaxValue;
		foreach (Pickup pickup in pickups) {
			if (!pickup.active) continue;
			float distance = Vector2.Distance(from, pickup.position);
			if (distance < best) {
				best = distance;
				position = pickup.position;
			}
		}
		return best < float.MaxValue;
	}

	// ---- Server: using items -----------------------------------------------------------------------------------

	// Returns true when the item took effect and should leave the player's hand.
	public bool ServerUseItem(ShipNetwork ship, PowerUpType type) {
		if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return false;
		if (MatchManager.Instance == null || !MatchManager.Instance.IsPlaying) return false;

		ShipController controller = ship.GetComponent<ShipController>();
		Health health = controller != null ? controller.health : null;
		if (health == null || health.IsDead || health.IsPilot.Value) return false;

		switch (type) {
			case PowerUpType.Missile:
				LaunchMissile(ship);
				ServerPlayItemSound(ItemSfx.Missile, ship.transform.position);
				return true;
			case PowerUpType.Repair:
				// At full health the kit has nothing to repair: using it just throws it away, so the hand is free
				// to pick up a different item.
				if (health.CurrentHealth.Value >= health.MaxHealth) return true;
				health.Heal(1);
				ServerPlayItemSound(ItemSfx.Heal, ship.transform.position);
				return true;
			case PowerUpType.Shield:
				// A shield is already up: like a repair kit at full health, pressing POWER throws the spare away so
				// the hand is free for another item.
				if (health.HasShield.Value) return true;
				health.GrantShield();
				ServerPlayItemSound(ItemSfx.Shield, ship.transform.position);
				return true;
			case PowerUpType.Lazer:
				FireLaser(ship);
				ServerPlayItemSound(ItemSfx.Laser, ship.transform.position);
				return true;
			case PowerUpType.Mine:
				PlaceMine(ship);
				return true;
			case PowerUpType.Clone:
				CreateDecoy(ship);
				ServerPlayItemSound(ItemSfx.Clone, ship.transform.position);
				return true;
			case PowerUpType.Shockwave:
				FireShockwave(ship);
				ServerPlayItemSound(ItemSfx.Shockwave, ship.transform.position);
				return true;
			case PowerUpType.SpreadShot:
				FireSpreadShot(ship, controller);
				ServerPlayItemSound(ItemSfx.SpreadShot, ship.transform.position);
				return true;
			case PowerUpType.BlackHole:
				Vector2 holeAt = ThrowBlackHole(ship);
				ServerPlayItemSound(ItemSfx.BlackHole, holeAt);
				return true;
			default:
				return false;
		}
	}

	private void LaunchMissile(ShipNetwork ship) {
		Vector2 direction = ship.transform.up;
		missiles.Add(new Missile {
			id = nextEntityId++,
			position = (Vector2)ship.transform.position + direction * 1f,
			direction = direction,
			ownerId = ship.PlayerId
		});
		dirty = true;
	}

	// A ring of force around the ship: enemy ships are knocked away (those right next to it are hurt too), and
	// enemy bullets and missiles inside it are destroyed. Pushes are sent as snapshots, like a bullet hit.
	private void FireShockwave(ShipNetwork ship) {
		Vector2 centre = ship.transform.position;
		ulong ownerId = ship.PlayerId;

		List<(ShipController controller, ShipNetwork network, bool hurt)> struck = new List<(ShipController, ShipNetwork, bool)>();
		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			if (playerId == ownerId) continue;
			ShipNetwork other = MatchManager.Instance.GetPlayer(playerId);
			if (other == null || !other.IsSpawned) continue;

			Vector2 offset = (Vector2)other.transform.position - centre;
			float distance = offset.magnitude;
			if (distance > ShockwaveRadius) continue;

			ShipController controller = other.GetComponent<ShipController>();
			if (controller == null || controller.rb == null) continue;
			Vector2 away = distance > 0.01f ? offset / distance : Random.insideUnitCircle.normalized;
			controller.rb.linearVelocity += away * ShockwavePush * (1f - 0.5f * distance / ShockwaveRadius);
			struck.Add((controller, other, distance <= ShockwaveDamageRadius));
		}
		// Push first, then hurt: a ship destroyed by the damage is despawned and cannot be synced any more.
		foreach (var hit in struck) hit.network.ServerSyncPlayerSnapshot();
		foreach (var hit in struck) {
			if (hit.hurt && hit.controller.health != null) hit.controller.health.TakeDamage(ShockwaveDamage, ownerId);
		}

		List<ProjectileBase> caught = new List<ProjectileBase>();
		foreach (ProjectileBase projectile in ProjectileBase.Active) {
			if (projectile == null || !projectile.IsSpawned || projectile.OwnerId == ownerId) continue;
			if (Vector2.Distance(projectile.transform.position, centre) <= ShockwaveRadius) caught.Add(projectile);
		}
		foreach (ProjectileBase projectile in caught) projectile.NetworkObject.Despawn();
		if (missiles.RemoveAll(m => m.ownerId != ownerId && Vector2.Distance(m.position, centre) <= ShockwaveRadius) > 0) dirty = true;
	}

	// A fan of bullets from the nose (no ammo used) and a big kick backwards.
	private void FireSpreadShot(ShipNetwork ship, ShipController controller) {
		Vector2 direction = ship.transform.up;
		controller.combat.ServerFireSpread(direction, SpreadBullets, SpreadFanDegrees);
		if (controller.rb != null && controller.stats != null) {
			controller.rb.AddForce(-direction * controller.stats.recoilForce * SpreadRecoil, ForceMode2D.Impulse);
		}
		ship.ServerSyncPlayerSnapshot();
	}

	// Thrown straight ahead, stopping short of a wall. Returns where it landed.
	private Vector2 ThrowBlackHole(ShipNetwork ship) {
		Vector2 direction = ship.transform.up;
		Vector2 origin = (Vector2)ship.transform.position + direction * 0.8f;
		float distance = BlackHoleThrowDistance;
		int count = Physics2D.Raycast(origin, direction, solidFilter, rayBuffer, BlackHoleThrowDistance);
		for (int i = 0; i < count; i++) {
			Collider2D collider = rayBuffer[i].collider;
			if (collider == null || IsShipOrProjectile(collider)) continue;
			distance = Mathf.Min(distance, Mathf.Max(0f, rayBuffer[i].distance - BlackHoleCoreRadius));
		}

		Vector2 position = origin + direction * distance;
		blackHoles.Add(new BlackHole {
			id = nextEntityId++,
			ownerId = ship.PlayerId,
			position = position,
			expireAt = Time.time + BlackHoleSeconds
		});
		dirty = true;
		return position;
	}

	// Every machine pulls the ships (BlackHoleView); the host hurts ships that reach the core and re-syncs
	// the ships it pulls now and then, so everyone agrees where they are.
	private void ServerTickBlackHoles() {
		for (int i = blackHoles.Count - 1; i >= 0; i--) {
			BlackHole hole = blackHoles[i];
			bool expired = Time.time >= hole.expireAt;
			bool sync = expired || Time.time >= hole.nextSyncAt;
			if (sync) hole.nextSyncAt = Time.time + BlackHoleSyncSeconds;

			List<ShipController> toHurt = null;
			foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
				if (playerId == hole.ownerId) continue;
				ShipNetwork other = MatchManager.Instance.GetPlayer(playerId);
				if (other == null || !other.IsSpawned) continue;

				float distance = Vector2.Distance(other.transform.position, hole.position);
				if (distance > BlackHolePullRadius) continue;
				if (sync) other.ServerSyncPlayerSnapshot();
				if (distance <= BlackHoleCoreRadius && hole.hurt.Add(playerId)) {
					ShipController controller = other.GetComponent<ShipController>();
					if (controller != null && controller.health != null) (toHurt ??= new List<ShipController>()).Add(controller);
				}
			}
			if (toHurt != null) {
				foreach (ShipController controller in toHurt) controller.health.TakeDamage(BlackHoleDamage, hole.ownerId);
			}

			if (expired) {
				blackHoles.RemoveAt(i);
				dirty = true;
			}
		}
	}

	// An instant beam straight ahead. It stops at the first wall and hurts the first enemy ship or decoy on the way.
	private void FireLaser(ShipNetwork ship) {
		Vector2 direction = ship.transform.up;
		Vector2 origin = (Vector2)ship.transform.position + direction * 0.8f;
		ulong ownerId = ship.PlayerId;

		float length = LaserRange;
		int count = Physics2D.Raycast(origin, direction, solidFilter, rayBuffer, LaserRange);
		for (int i = 0; i < count; i++) {
			Collider2D collider = rayBuffer[i].collider;
			if (collider == null || IsShipOrProjectile(collider)) continue;
			length = Mathf.Min(length, rayBuffer[i].distance);
		}

		// Find the nearest enemy along the beam.
		ShipNetwork hitShip = null;
		Decoy hitDecoy = null;
		float nearest = length;

		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			if (playerId == ownerId) continue;

			ShipNetwork other = MatchManager.Instance.GetPlayer(playerId);
			if (other == null || !other.IsSpawned) continue;

			if (DistanceAlongBeam(origin, direction, other.transform.position, LaserHitRadius, out float along) && along < nearest) {
				nearest = along;
				hitShip = other;
				hitDecoy = null;
			}
		}
		foreach (Decoy decoy in decoys) {
			if (decoy.ownerId == ownerId) continue;

			if (DistanceAlongBeam(origin, direction, decoy.position, LaserHitRadius, out float along) && along < nearest) {
				nearest = along;
				hitShip = null;
				hitDecoy = decoy;
			}
		}

		if (hitShip != null) {
			ShipController controller = hitShip.GetComponent<ShipController>();
			if (controller != null && controller.health != null) controller.health.TakeDamage(LaserDamage, ownerId);
			hitShip.ServerSyncPlayerSnapshot();
		} else if (hitDecoy != null) {
			DestroyDecoy(hitDecoy);
		}

		beams.Add(new Beam {
			id = nextEntityId++,
			start = origin,
			end = origin + direction * nearest,
			expireAt = Time.time + LaserShowSeconds
		});
		dirty = true;
	}

	// True when the point sits within `radius` of the beam; `along` is how far down the beam it is.
	private static bool DistanceAlongBeam(Vector2 origin, Vector2 direction, Vector2 point, float radius, out float along) {
		Vector2 offset = point - origin;
		along = Vector2.Dot(offset, direction);
		if (along < 0f) return false;

		float sideways = Mathf.Abs(offset.x * direction.y - offset.y * direction.x);
		return sideways <= radius;
	}

	// A mine dropped behind the ship. It arms after a moment and goes off when an enemy ship comes close.
	private void PlaceMine(ShipNetwork ship) {
		Vector2 position = (Vector2)ship.transform.position - (Vector2)ship.transform.up * 1.2f;
		if (HitsSolid(position, 0.4f, out _)) position = ship.transform.position;

		mines.Add(new Mine {
			id = nextEntityId++,
			position = position,
			ownerId = ship.PlayerId,
			armedAt = Time.time + MineArmSeconds,
			expireAt = Time.time + MineLifetime
		});
		dirty = true;
	}

	// A ghost copy of the ship: it soaks up one hit and draws enemy missiles.
	private void CreateDecoy(ShipNetwork ship) {
		Vector2 position = (Vector2)ship.transform.position - (Vector2)ship.transform.up * 1.6f;
		if (HitsSolid(position, DecoyRadius, out _)) position = ship.transform.position;

		Decoy decoy = new Decoy {
			id = nextEntityId++,
			ownerId = ship.PlayerId,
			position = position,
			angle = ship.transform.eulerAngles.z,
			skin = (byte)Mathf.Clamp(ship.SkinIndex, 0, 255),
			expireAt = Time.time + DecoyLifetime
		};

		// A real collider on the host, so bullets and dashes can hit it.
		GameObject body = new GameObject("Decoy");
		body.transform.SetParent(transform, false);
		body.transform.position = position;
		body.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
		body.AddComponent<CircleCollider2D>().radius = DecoyRadius;
		DecoyBody decoyBody = body.AddComponent<DecoyBody>();
		decoyBody.ownerId = decoy.ownerId;
		decoyBody.system = this;
		decoyBody.decoy = decoy;
		decoy.body = body;

		decoys.Add(decoy);
		dirty = true;
	}

	// Called by DecoyBody when something hits the decoy's collider.
	internal void HitDecoyObject(object decoyObject, ulong dealerId) {
		if (decoyObject is Decoy decoy && dealerId != decoy.ownerId) DestroyDecoy(decoy);
	}

	private void DestroyDecoy(Decoy decoy) {
		if (decoy.body != null) Destroy(decoy.body);
		decoys.Remove(decoy);
		dirty = true;
	}

	// ---- Server: missiles --------------------------------------------------------------------------------------

	private void ServerTickMissiles(float deltaTime) {
		for (int i = missiles.Count - 1; i >= 0; i--) {
			Missile missile = missiles[i];
			missile.age += deltaTime;

			if (missile.age >= MissileStraightSeconds && TryFindTarget(missile, out Vector2 targetPosition)) {
				Vector2 wanted = (targetPosition - missile.position).normalized;
				float angle = Vector2.SignedAngle(missile.direction, wanted);
				float turn = Mathf.Clamp(angle, -MissileTurnRate * deltaTime, MissileTurnRate * deltaTime);
				missile.direction = Rotate(missile.direction, turn);
			}
			missile.position += missile.direction * (MissileSpeed * deltaTime);

			if (missile.age >= MissileLifetime) {
				missiles.RemoveAt(i);
			} else if (MissileHitSomething(missile)) {
				ServerPlayItemSound(ItemSfx.MissileExplode, missile.position);
				missiles.RemoveAt(i);
			}
		}
		dirty = true;
	}

	// The nearest enemy ship or decoy.
	private bool TryFindTarget(Missile missile, out Vector2 targetPosition) {
		targetPosition = Vector2.zero;
		float bestDistance = MissileSearchRange;
		bool found = false;

		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			if (playerId == missile.ownerId) continue;

			ShipNetwork ship = MatchManager.Instance.GetPlayer(playerId);
			if (ship == null || !ship.IsSpawned) continue;

			float distance = Vector2.Distance(missile.position, ship.transform.position);
			if (distance < bestDistance && InSeekCone(missile, ship.transform.position)) {
				bestDistance = distance;
				targetPosition = ship.transform.position;
				found = true;
			}
		}
		foreach (Decoy decoy in decoys) {
			if (decoy.ownerId == missile.ownerId) continue;

			float distance = Vector2.Distance(missile.position, decoy.position);
			if (distance < bestDistance && InSeekCone(missile, decoy.position)) {
				bestDistance = distance;
				targetPosition = decoy.position;
				found = true;
			}
		}
		return found;
	}

	// A missile only notices targets ahead of it, so a sharp turn or getting behind it shakes it off.
	private static bool InSeekCone(Missile missile, Vector2 target) {
		return Vector2.Angle(missile.direction, target - missile.position) <= MissileSeekAngle;
	}

	private bool MissileHitSomething(Missile missile) {
		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			if (playerId == missile.ownerId) continue;

			ShipNetwork ship = MatchManager.Instance.GetPlayer(playerId);
			if (ship == null || !ship.IsSpawned) continue;
			if (Vector2.Distance(missile.position, ship.transform.position) > MissileHitRadius) continue;

			ShipController controller = ship.GetComponent<ShipController>();
			if (controller != null && controller.health != null) controller.health.TakeDamage(MissileDamage, missile.ownerId);
			ship.ServerSyncPlayerSnapshot();
			return true;
		}

		for (int i = decoys.Count - 1; i >= 0; i--) {
			Decoy decoy = decoys[i];
			if (decoy.ownerId == missile.ownerId) continue;
			if (Vector2.Distance(missile.position, decoy.position) > MissileHitRadius) continue;

			DestroyDecoy(decoy);
			return true;
		}

		if (HitsSolid(missile.position, MissileWallRadius, out Collider2D solid)) {
			if (solid.TryGetComponent(out IDamageable damageable)) damageable.TakeDamage(MissileDamage, missile.ownerId);
			return true;
		}
		return false;
	}

	// ---- Server: mines, decoys and beams -----------------------------------------------------------------------

	private void ServerTickMines() {
		for (int i = mines.Count - 1; i >= 0; i--) {
			Mine mine = mines[i];
			if (Time.time >= mine.expireAt) {
				ServerPlayItemSound(ItemSfx.BombExplode, mine.position);
				mines.RemoveAt(i);
				dirty = true;
				continue;
			}
			if (Time.time < mine.armedAt) continue;

			ShipNetwork trigger = FindShipNear(mine.position, MineTriggerRadius, mine.ownerId);
			if (trigger == null) continue;

			ServerPlayItemSound(ItemSfx.BombExplode, mine.position);
			foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
				if (playerId == mine.ownerId) continue;
				ShipNetwork victim = MatchManager.Instance.GetPlayer(playerId);
				if (victim == null || !victim.IsSpawned) continue;
				if (Vector2.Distance(mine.position, victim.transform.position) > MineBlastRadius) continue;

				ShipController controller = victim.GetComponent<ShipController>();
				if (controller != null && controller.health != null) controller.health.TakeDamage(MineDamage, mine.ownerId);
				victim.ServerSyncPlayerSnapshot();
			}
			mines.RemoveAt(i);
			dirty = true;
		}
	}

	private ShipNetwork FindShipNear(Vector2 position, float radius, ulong ignoreOwnerId) {
		foreach (ulong playerId in MatchManager.Instance.GetPlayerIds()) {
			if (playerId == ignoreOwnerId) continue;

			ShipNetwork ship = MatchManager.Instance.GetPlayer(playerId);
			if (ship == null || !ship.IsSpawned) continue;
			if (Vector2.Distance(position, ship.transform.position) <= radius) return ship;
		}
		return null;
	}

	private void ServerExpireTimedItems() {
		for (int i = decoys.Count - 1; i >= 0; i--) {
			if (Time.time >= decoys[i].expireAt) DestroyDecoy(decoys[i]);
		}
		for (int i = beams.Count - 1; i >= 0; i--) {
			if (Time.time < beams[i].expireAt) continue;
			beams.RemoveAt(i);
			dirty = true;
		}
	}

	// ---- Server: helpers ---------------------------------------------------------------------------------------

	// Walls and crates count; ships, bullets and pickup triggers do not.
	private bool HitsSolid(Vector2 position, float radius, out Collider2D hit) {
		int count = Physics2D.OverlapCircle(position, radius, solidFilter, overlapBuffer);
		for (int i = 0; i < count; i++) {
			Collider2D collider = overlapBuffer[i];
			if (IsShipOrProjectile(collider) || collider.GetComponentInParent<DecoyBody>() != null) continue;

			hit = collider;
			return true;
		}
		hit = null;
		return false;
	}

	private static bool IsShipOrProjectile(Collider2D collider) {
		return collider.GetComponentInParent<ShipNetwork>() != null
			|| collider.GetComponentInParent<ProjectileBase>() != null
			|| collider.GetComponentInParent<DecoyBody>() != null;
	}

	private static Vector2 Rotate(Vector2 vector, float degrees) {
		float radians = degrees * Mathf.Deg2Rad;
		float cos = Mathf.Cos(radians);
		float sin = Mathf.Sin(radians);
		return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
	}

	// ---- Server: tick and network ------------------------------------------------------------------------------

	private void ServerTick(NetworkManager nm) {
		bool playing = MatchManager.Instance != null && MatchManager.Instance.IsPlaying;

		if (playing) {
			ServerCollectPickups();
			ServerRespawnPickups();
			ServerTickMines();
			if (blackHoles.Count > 0) ServerTickBlackHoles();
			ServerExpireTimedItems();
			if (missiles.Count > 0) ServerTickMissiles(Time.deltaTime);
		} else if (missiles.Count + mines.Count + decoys.Count + beams.Count + blackHoles.Count > 0) {
			ClearEntities();
		}

		bool keepAlive = Time.time >= nextKeepAliveAt;
		if ((dirty && Time.time >= nextSendAt) || keepAlive) {
			nextSendAt = Time.time + SendInterval;
			nextKeepAliveAt = Time.time + KeepAliveInterval;
			dirty = false;
			Broadcast(nm);
		}
	}

	// What is sent over the network: the same lists the host draws from.
	private class Snapshot {
		// `wait` is the time until a taken pickup comes back (0 while it is on the map).
		public readonly List<(ushort id, PowerUpType type, Vector2 position, float wait)> pickups = new List<(ushort, PowerUpType, Vector2, float)>();
		public readonly List<(ushort id, Vector2 position, float angle)> missiles = new List<(ushort, Vector2, float)>();
		public readonly List<(ushort id, Vector2 position, bool armed)> mines = new List<(ushort, Vector2, bool)>();
		public readonly List<(ushort id, Vector2 position, float angle, byte skin)> decoys = new List<(ushort, Vector2, float, byte)>();
		public readonly List<(ushort id, Vector2 start, Vector2 end)> beams = new List<(ushort, Vector2, Vector2)>();
		public readonly List<(ushort id, Vector2 position, ulong ownerId)> blackHoles = new List<(ushort, Vector2, ulong)>();
	}

	private void Broadcast(NetworkManager nm) {
		Snapshot snapshot = new Snapshot();
		foreach (Pickup pickup in pickups) {
			float wait = pickup.active ? 0f : Mathf.Max(0.01f, pickup.respawnAt - Time.time);
			snapshot.pickups.Add((pickup.id, pickup.type, pickup.position, wait));
		}
		foreach (Missile missile in missiles) {
			snapshot.missiles.Add((missile.id, missile.position, Mathf.Atan2(missile.direction.y, missile.direction.x) * Mathf.Rad2Deg - 90f));
		}
		foreach (Mine mine in mines) {
			snapshot.mines.Add((mine.id, mine.position, Time.time >= mine.armedAt));
		}
		foreach (Decoy decoy in decoys) {
			snapshot.decoys.Add((decoy.id, decoy.position, decoy.angle, decoy.skin));
		}
		foreach (Beam beam in beams) {
			snapshot.beams.Add((beam.id, beam.start, beam.end));
		}
		foreach (BlackHole hole in blackHoles) {
			snapshot.blackHoles.Add((hole.id, hole.position, hole.ownerId));
		}

		// The host never receives its own message, so draw its view directly.
		ApplySnapshot(snapshot);

		if (nm.CustomMessagingManager == null) return;

		int capacity = 8 + snapshot.pickups.Count * 15 + snapshot.missiles.Count * 14 + snapshot.mines.Count * 11
			+ snapshot.decoys.Count * 15 + snapshot.beams.Count * 18 + 1 + snapshot.blackHoles.Count * 18;
		using FastBufferWriter writer = new FastBufferWriter(capacity, Allocator.Temp);

		writer.WriteValueSafe((byte)snapshot.pickups.Count);
		foreach (var pickup in snapshot.pickups) {
			writer.WriteValueSafe(pickup.id);
			writer.WriteValueSafe((byte)pickup.type);
			writer.WriteValueSafe(pickup.position.x);
			writer.WriteValueSafe(pickup.position.y);
			writer.WriteValueSafe(pickup.wait);
		}
		writer.WriteValueSafe((byte)snapshot.missiles.Count);
		foreach (var missile in snapshot.missiles) {
			writer.WriteValueSafe(missile.id);
			writer.WriteValueSafe(missile.position.x);
			writer.WriteValueSafe(missile.position.y);
			writer.WriteValueSafe(missile.angle);
		}
		writer.WriteValueSafe((byte)snapshot.mines.Count);
		foreach (var mine in snapshot.mines) {
			writer.WriteValueSafe(mine.id);
			writer.WriteValueSafe(mine.position.x);
			writer.WriteValueSafe(mine.position.y);
			writer.WriteValueSafe(mine.armed);
		}
		writer.WriteValueSafe((byte)snapshot.decoys.Count);
		foreach (var decoy in snapshot.decoys) {
			writer.WriteValueSafe(decoy.id);
			writer.WriteValueSafe(decoy.position.x);
			writer.WriteValueSafe(decoy.position.y);
			writer.WriteValueSafe(decoy.angle);
			writer.WriteValueSafe(decoy.skin);
		}
		writer.WriteValueSafe((byte)snapshot.beams.Count);
		foreach (var beam in snapshot.beams) {
			writer.WriteValueSafe(beam.id);
			writer.WriteValueSafe(beam.start.x);
			writer.WriteValueSafe(beam.start.y);
			writer.WriteValueSafe(beam.end.x);
			writer.WriteValueSafe(beam.end.y);
		}
		writer.WriteValueSafe((byte)snapshot.blackHoles.Count);
		foreach (var hole in snapshot.blackHoles) {
			writer.WriteValueSafe(hole.id);
			writer.WriteValueSafe(hole.position.x);
			writer.WriteValueSafe(hole.position.y);
			writer.WriteValueSafe(hole.ownerId);
		}
		nm.CustomMessagingManager.SendNamedMessageToAll(StateMessageName, writer);
	}

	private void OnStateMessage(ulong senderId, FastBufferReader reader) {
		if (NetworkManager.Singleton.IsServer) return;

		Snapshot snapshot = new Snapshot();

		reader.ReadValueSafe(out byte pickupCount);
		if (pickupCount > MaxEntries) return;
		for (int i = 0; i < pickupCount; i++) {
			reader.ReadValueSafe(out ushort id);
			reader.ReadValueSafe(out byte type);
			reader.ReadValueSafe(out float x);
			reader.ReadValueSafe(out float y);
			reader.ReadValueSafe(out float wait);
			snapshot.pickups.Add((id, (PowerUpType)type, new Vector2(x, y), wait));
		}

		reader.ReadValueSafe(out byte missileCount);
		if (missileCount > MaxEntries) return;
		for (int i = 0; i < missileCount; i++) {
			reader.ReadValueSafe(out ushort id);
			reader.ReadValueSafe(out float x);
			reader.ReadValueSafe(out float y);
			reader.ReadValueSafe(out float angle);
			snapshot.missiles.Add((id, new Vector2(x, y), angle));
		}

		reader.ReadValueSafe(out byte mineCount);
		if (mineCount > MaxEntries) return;
		for (int i = 0; i < mineCount; i++) {
			reader.ReadValueSafe(out ushort id);
			reader.ReadValueSafe(out float x);
			reader.ReadValueSafe(out float y);
			reader.ReadValueSafe(out bool armed);
			snapshot.mines.Add((id, new Vector2(x, y), armed));
		}

		reader.ReadValueSafe(out byte decoyCount);
		if (decoyCount > MaxEntries) return;
		for (int i = 0; i < decoyCount; i++) {
			reader.ReadValueSafe(out ushort id);
			reader.ReadValueSafe(out float x);
			reader.ReadValueSafe(out float y);
			reader.ReadValueSafe(out float angle);
			reader.ReadValueSafe(out byte skin);
			snapshot.decoys.Add((id, new Vector2(x, y), angle, skin));
		}

		reader.ReadValueSafe(out byte beamCount);
		if (beamCount > MaxEntries) return;
		for (int i = 0; i < beamCount; i++) {
			reader.ReadValueSafe(out ushort id);
			reader.ReadValueSafe(out float fromX);
			reader.ReadValueSafe(out float fromY);
			reader.ReadValueSafe(out float toX);
			reader.ReadValueSafe(out float toY);
			snapshot.beams.Add((id, new Vector2(fromX, fromY), new Vector2(toX, toY)));
		}

		reader.ReadValueSafe(out byte holeCount);
		if (holeCount > MaxEntries) return;
		for (int i = 0; i < holeCount; i++) {
			reader.ReadValueSafe(out ushort id);
			reader.ReadValueSafe(out float x);
			reader.ReadValueSafe(out float y);
			reader.ReadValueSafe(out ulong owner);
			snapshot.blackHoles.Add((id, new Vector2(x, y), owner));
		}

		ApplySnapshot(snapshot);
	}

	// Plays an item sound on the host, then sends it to the other players so everyone hears the same event.
	private void ServerPlayItemSound(ItemSfx sfx, Vector3 position) {
		if (AudioManager.Instance != null) AudioManager.Instance.PlayItemSound(sfx, position);
		PlayItemVisual(sfx, position);

		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || nm.CustomMessagingManager == null) return;

		using FastBufferWriter writer = new FastBufferWriter(sizeof(byte) + sizeof(float) * 2, Allocator.Temp);
		writer.WriteValueSafe((byte)sfx);
		writer.WriteValueSafe(position.x);
		writer.WriteValueSafe(position.y);
		nm.CustomMessagingManager.SendNamedMessageToAll(SoundMessageName, writer);
	}

	// Plays a sound only for the player it concerns (the one who picked something up). Bots hear nothing.
	private void ServerPlayItemSoundFor(ShipNetwork ship, ItemSfx sfx, Vector3 position) {
		if (ship == null || ship.IsBot) return;

		NetworkManager nm = NetworkManager.Singleton;
		if (ship.OwnerClientId == nm.LocalClientId) {
			if (AudioManager.Instance != null) AudioManager.Instance.PlayItemSound(sfx, position);
			return;
		}
		if (nm.CustomMessagingManager == null) return;

		using FastBufferWriter writer = new FastBufferWriter(sizeof(byte) + sizeof(float) * 2, Allocator.Temp);
		writer.WriteValueSafe((byte)sfx);
		writer.WriteValueSafe(position.x);
		writer.WriteValueSafe(position.y);
		nm.CustomMessagingManager.SendNamedMessage(SoundMessageName, ship.OwnerClientId, writer);
	}

	// The host never receives its own message, so it has already played the sound above.
	private void OnSoundMessage(ulong senderId, FastBufferReader reader) {
		if (NetworkManager.Singleton.IsServer) return;

		reader.ReadValueSafe(out byte sfx);
		reader.ReadValueSafe(out float x);
		reader.ReadValueSafe(out float y);

		if (AudioManager.Instance != null) AudioManager.Instance.PlayItemSound((ItemSfx)sfx, new Vector3(x, y, 0f));
		PlayItemVisual((ItemSfx)sfx, new Vector3(x, y, 0f));
	}

	// Every machine: the flash that goes with an item sound (the sound message already says where).
	private static void PlayItemVisual(ItemSfx sfx, Vector3 position) {
		switch (sfx) {
			case ItemSfx.Shockwave:
				GameEffects.Ring(position, new Color(0.45f, 0.85f, 1f, 0.95f), 1f, ShockwaveRadius * 2f, 0.35f);
				GameEffects.Ring(position, new Color(1f, 0.55f, 0.55f, 0.9f), 0.6f, ShockwaveDamageRadius * 2f, 0.25f);
				GameEffects.HitSparks(position);
				break;
			case ItemSfx.SpreadShot:
				GameEffects.HitSparks(position);
				GameEffects.ShakeCamera(0.12f, 0.12f);
				break;
		}
	}

	private void EnsureHandlerRegistered(NetworkManager nm) {
		if (nm.CustomMessagingManager == null || nm.CustomMessagingManager == registeredMessaging) return;

		nm.CustomMessagingManager.RegisterNamedMessageHandler(StateMessageName, OnStateMessage);
		nm.CustomMessagingManager.RegisterNamedMessageHandler(SoundMessageName, OnSoundMessage);
		registeredMessaging = nm.CustomMessagingManager;
	}

	private void UnregisterHandler() {
		if (registeredMessaging == null) return;
		if (NetworkManager.Singleton != null && NetworkManager.Singleton.CustomMessagingManager == registeredMessaging) {
			registeredMessaging.UnregisterNamedMessageHandler(StateMessageName);
			registeredMessaging.UnregisterNamedMessageHandler(SoundMessageName);
		}
		registeredMessaging = null;
	}

	// ---- Drawing (every machine) -------------------------------------------------------------------------------

	private void ApplySnapshot(Snapshot snapshot) {
		HashSet<ushort> seen = new HashSet<ushort>();

		// Pickups: create new ones, drop the ones that are gone.
		foreach (var pickup in snapshot.pickups) {
			seen.Add(pickup.id);
			if (!pickupViews.TryGetValue(pickup.id, out View view)) {
				view = CreateView($"Pickup_{pickup.id}", ItemIcons.Get(pickup.type), -50, 1f);
				pickupViews[pickup.id] = view;
				view.go.transform.position = pickup.position;
			} else {
				view.go.GetComponent<SpriteRenderer>().sprite = ItemIcons.Get(pickup.type);
			}
			view.target = pickup.position;
			view.baseY = pickup.position.y;

			bool waiting = pickup.wait > 0f;
			view.waiting = waiting;
			view.waitLeft = pickup.wait;
			view.waitReceivedAt = Time.time;
			view.go.GetComponent<SpriteRenderer>().color = waiting ? new Color(1f, 1f, 1f, 0.25f) : Color.white;
			if (view.ring == null) view.ring = CreateRing(view.go.transform);
			view.ring.enabled = waiting;
		}
		RemoveViews(pickupViews, seen, 0f);

		// Missiles leave a small puff where they disappear.
		seen.Clear();
		foreach (var missile in snapshot.missiles) {
			seen.Add(missile.id);
			if (!missileViews.TryGetValue(missile.id, out View view)) {
				view = CreateView($"Missile_{missile.id}", ItemIcons.Get(PowerUpType.Missile), 4, 0.7f);
				missileViews[missile.id] = view;
				view.go.transform.position = missile.position;
			}
			view.target = missile.position;
			view.go.transform.rotation = Quaternion.Euler(0f, 0f, missile.angle);
		}
		RemoveViews(missileViews, seen, 1f);

		// Mines: dim until armed, then they blink.
		seen.Clear();
		foreach (var mine in snapshot.mines) {
			seen.Add(mine.id);
			if (!mineViews.TryGetValue(mine.id, out View view)) {
				view = CreateView($"Mine_{mine.id}", ItemIcons.Get(PowerUpType.Mine), -40, MineViewScale);
				mineViews[mine.id] = view;
				// The beep runs for as long as the mine exists; it stops when the view is removed (explode or expire).
				if (AudioManager.Instance != null) AudioManager.Instance.StartBombBeep(view.go.transform);
			}
			view.go.transform.position = mine.position;
			view.target = mine.position;
			view.baseY = mine.armed ? 1f : 0f; // reused as the "armed" flag
		}
		RemoveViews(mineViews, seen, MineExplosionScale);

		// Decoys wear the owner's ship look as a pale ghost.
		seen.Clear();
		foreach (var decoy in snapshot.decoys) {
			seen.Add(decoy.id);
			if (!decoyViews.TryGetValue(decoy.id, out View view)) {
				view = CreateView($"Decoy_{decoy.id}", ShipSkins.Get(decoy.skin), -1, 1f);
				view.go.GetComponent<SpriteRenderer>().color = new Color(0.6f, 0.9f, 1f, 0.7f);
				decoyViews[decoy.id] = view;
			}
			view.go.transform.position = decoy.position;
			view.go.transform.rotation = Quaternion.Euler(0f, 0f, decoy.angle);
		}
		RemoveViews(decoyViews, seen, 1f);

		// Laser beams: a thin stretched strip between the two points.
		seen.Clear();
		foreach (var beam in snapshot.beams) {
			seen.Add(beam.id);
			if (!beamViews.TryGetValue(beam.id, out View view)) {
				if (pixelSprite == null) pixelSprite = CreatePixelSprite();
				view = CreateView($"Beam_{beam.id}", pixelSprite, 3, 1f);
				view.go.GetComponent<SpriteRenderer>().color = new Color(0.6f, 0.95f, 1f, 1f);
				beamViews[beam.id] = view;
				// The host keeps a beam for a fifth of a second; every screen adds its own longer flash.
				LaserFlash.Play(beam.start, beam.end);
			}
			Vector2 delta = beam.end - beam.start;
			view.go.transform.position = (beam.start + beam.end) / 2f;
			view.go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
			view.go.transform.localScale = new Vector3(delta.magnitude, 0.18f, 1f);
		}
		RemoveViews(beamViews, seen, 0f);

		// Black holes: the view also pulls the ships on this machine.
		seen.Clear();
		foreach (var hole in snapshot.blackHoles) {
			seen.Add(hole.id);
			if (blackHoleViews.ContainsKey(hole.id)) continue;
			BlackHoleView view = BlackHoleView.Create(hole.position, hole.ownerId);
			view.transform.SetParent(transform, true);
			blackHoleViews[hole.id] = view;
		}
		staleIds.Clear();
		foreach (var pair in blackHoleViews) {
			if (!seen.Contains(pair.Key)) staleIds.Add(pair.Key);
		}
		foreach (ushort id in staleIds) {
			if (blackHoleViews[id] != null) {
				SpawnPuff(blackHoleViews[id].transform.position, 1.5f);
				Destroy(blackHoleViews[id].gameObject);
			}
			blackHoleViews.Remove(id);
		}
	}

	private static SpriteRenderer CreateRing(Transform parent) {
		GameObject go = new GameObject("RespawnRing");
		go.transform.SetParent(parent, false);
		SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
		renderer.sprite = RingSprite(0);
		renderer.sortingOrder = -49;
		renderer.enabled = false;
		return renderer;
	}

	// A 12-segment pixel ring with `lit` segments filled, clockwise from the top. All 13 states are drawn once.
	private static Sprite RingSprite(int lit) {
		if (ringSprites == null) {
			ringSprites = new Sprite[13];
			const int size = 40;
			float centre = (size - 1) / 2f;
			for (int state = 0; state <= 12; state++) {
				Color32[] pixels = new Color32[size * size];
				for (int y = 0; y < size; y++) {
					for (int x = 0; x < size; x++) {
						float dx = x - centre;
						float dy = y - centre;
						float distance = Mathf.Sqrt(dx * dx + dy * dy);
						Color32 color = new Color32(0, 0, 0, 0);
						if (distance <= 19.5f && distance > 16.5f) {
							// Angle measured clockwise from 12 o'clock, 0..360.
							float angle = Mathf.Repeat(90f - Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, 360f);
							int segment = Mathf.FloorToInt(angle / 30f);
							bool gap = Mathf.Repeat(angle, 30f) > 24f;
							if (!gap) color = segment < state ? new Color32(0x4f, 0xc3, 0xe6, 255) : new Color32(0x3c, 0x4a, 0x70, 160);
						}
						pixels[y * size + x] = color;
					}
				}
				Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
					filterMode = FilterMode.Point,
					wrapMode = TextureWrapMode.Clamp
				};
				texture.SetPixels32(pixels);
				texture.Apply();
				ringSprites[state] = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
			}
		}
		return ringSprites[Mathf.Clamp(lit, 0, 12)];
	}

	private View CreateView(string objectName, Sprite sprite, int sortingOrder, float scale) {
		GameObject go = new GameObject(objectName);
		go.transform.SetParent(transform, false);
		go.transform.localScale = Vector3.one * scale;

		SpriteRenderer spriteRenderer = go.AddComponent<SpriteRenderer>();
		spriteRenderer.sprite = sprite;
		spriteRenderer.sortingOrder = sortingOrder;
		return new View { go = go };
	}

	// `puff` is the size of the explosion left where each removed view was (0 for none).
	private void RemoveViews(Dictionary<ushort, View> views, HashSet<ushort> keep, float puff) {
		staleIds.Clear();
		foreach (var pair in views) {
			if (!keep.Contains(pair.Key)) staleIds.Add(pair.Key);
		}

		foreach (ushort id in staleIds) {
			if (puff > 0f) SpawnPuff(views[id].go.transform.position, puff);
			Destroy(views[id].go);
			views.Remove(id);
		}
	}

	private void SpawnPuff(Vector3 position, float size) {
		if (puffSprite == null) puffSprite = CreatePuffSprite();

		GameObject go = new GameObject("Puff");
		go.transform.SetParent(transform, false);
		go.transform.position = position;
		SpriteRenderer spriteRenderer = go.AddComponent<SpriteRenderer>();
		spriteRenderer.sprite = puffSprite;
		spriteRenderer.sortingOrder = 6;
		go.AddComponent<PuffEffect>().size = size;
		// Big blasts (mines) also get a shockwave ring as wide as the blast.
		if (size > 1f) GameEffects.Ring(position, new Color(1f, 0.6f, 0.25f, 0.9f), 1f, MineBlastRadius * 2f, 0.4f);
	}

	private static Sprite CreatePixelSprite() {
		Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixel(0, 0, Color.white);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f, 0, SpriteMeshType.FullRect);
	}

	private static Sprite CreatePuffSprite() {
		const int size = 32;
		Color32 hot = new Color32(0xff, 0xe0, 0x60, 255);
		Color32 mid = new Color32(0xff, 0x9a, 0x2e, 255);
		Color32 edge = new Color32(0xd9, 0x3b, 0x3b, 255);
		Color32 clear = new Color32(0, 0, 0, 0);

		Color32[] pixels = new Color32[size * size];
		float centre = (size - 1) / 2f;
		for (int y = 0; y < size; y++) {
			for (int x = 0; x < size; x++) {
				float distance = Vector2.Distance(new Vector2(x, y), new Vector2(centre, centre));
				pixels[y * size + x] = distance < 5f ? hot : distance < 10f ? mid : distance < 14f ? edge : clear;
			}
		}

		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false) {
			filterMode = FilterMode.Point,
			wrapMode = TextureWrapMode.Clamp
		};
		texture.SetPixels32(pixels);
		texture.Apply();
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 32f, 0, SpriteMeshType.FullRect);
	}

	private void AnimateViews() {
		float follow = 1f - Mathf.Exp(-20f * Time.deltaTime);

		foreach (View view in pickupViews.Values) {
			// Pickups hover gently so they stand out from the floor; taken ones sit still.
			float bob = view.waiting ? 0f : Mathf.Sin(Time.time * 3f) * 0.12f;
			Vector3 target = new Vector3(view.target.x, view.baseY + bob, 0f);
			view.go.transform.position = Vector3.Lerp(view.go.transform.position, target, follow);

			if (view.waiting && view.ring != null) {
				float left = Mathf.Max(0f, view.waitLeft - (Time.time - view.waitReceivedAt));
				float filled = 1f - Mathf.Clamp01(left / PickupRespawnSeconds);
				view.ring.sprite = RingSprite(Mathf.FloorToInt(filled * 12f));
			}
		}
		foreach (View view in missileViews.Values) {
			view.go.transform.position = Vector3.Lerp(view.go.transform.position, view.target, follow);
		}
		foreach (View view in mineViews.Values) {
			SpriteRenderer spriteRenderer = view.go.GetComponent<SpriteRenderer>();
			if (view.baseY < 0.5f) {
				spriteRenderer.color = new Color(1f, 1f, 1f, 0.45f); // not armed yet
			} else {
				float blink = Mathf.Sin(Time.time * 8f) * 0.5f + 0.5f;
				spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.4f, 0.4f, 1f), blink);
			}
		}
	}
}

// The solid part of a decoy, on the host only. Bullets and dashes that hit it destroy it.
public class DecoyBody : MonoBehaviour, IDamageable {
	internal ulong ownerId;
	internal ItemSystem system;
	internal object decoy;

	public void TakeDamage(int amount, ulong dealerId) {
		if (system != null) system.HitDecoyObject(decoy, dealerId);
	}
}

// A short flash that grows and fades, then removes itself.
public class PuffEffect : MonoBehaviour {
	private const float Duration = 0.25f;

	public float size = 1f;

	private SpriteRenderer spriteRenderer;
	private float age;

	private void Awake() {
		spriteRenderer = GetComponent<SpriteRenderer>();
	}

	private void Update() {
		age += Time.deltaTime;
		float t = age / Duration;
		if (t >= 1f) {
			Destroy(gameObject);
			return;
		}

		transform.localScale = Vector3.one * (0.6f + t * 1.4f) * size;
		Color color = spriteRenderer.color;
		color.a = 1f - t;
		spriteRenderer.color = color;
	}
}
