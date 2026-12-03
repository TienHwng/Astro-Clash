using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// The local player's numbers for the result screen: kills, deaths, accuracy and favourite item, plus a small
// title such as SHARPSHOOTER. Everything is counted on this device from events it already sees, so nothing
// new goes over the network. Classic mode adds up the whole match; Quick Match starts again each match.
public static class MatchStats {
	// A bullet that disappears this close to another ship counted as a hit (bullet hits are decided on the host).
	private const float HitDistance = 1.3f;

	public static int Kills { get; private set; }
	public static int Deaths { get; private set; }
	public static int Shots { get; private set; }
	public static int Hits { get; private set; }
	public static int ItemsUsed { get; private set; }
	public static float Accuracy => Shots > 0 ? Mathf.Clamp01((float)Hits / Shots) : 0f;

	private static readonly Dictionary<PowerUpType, int> itemCounts = new Dictionary<PowerUpType, int>();

	public static void Reset() {
		Kills = Deaths = Shots = Hits = ItemsUsed = 0;
		itemCounts.Clear();
	}

	private static bool Counting => MatchManager.Instance != null && MatchManager.Instance.IsPlaying;

	private static ulong LocalId {
		get {
			NetworkManager nm = NetworkManager.Singleton;
			return nm != null && nm.IsListening ? nm.LocalClientId : ulong.MaxValue;
		}
	}

	public static void ShotFired(ShipNetwork shooter) {
		if (!Counting || shooter == null || !shooter.IsOwner || shooter.IsBot) return;
		Shots++;
	}

	// Called on every machine when a projectile goes away.
	public static void BulletGone(ulong ownerId, Vector2 position) {
		if (!Counting || ownerId != LocalId) return;
		foreach (ShipNetwork ship in ShipNetwork.All) {
			if (ship == null || ship.PlayerId == ownerId) continue;
			if (Vector2.Distance(ship.transform.position, position) <= HitDistance) {
				Hits = Mathf.Min(Shots, Hits + 1);
				GameEffects.HitMarker(position);
				Haptics.Play(Haptics.Strength.Light);
				return;
			}
		}
	}

	public static void Kill(ulong killerId, ulong victimId, KillKind kind) {
		ulong me = LocalId;
		if (kind == KillKind.Kill && killerId == me && victimId != me) {
			Kills++;
			Haptics.Play(Haptics.Strength.Heavy);
			// The victim's ship is still there when the kill is announced (the despawn comes after it).
			ShipNetwork victim = ShipNetwork.Find(victimId);
			if (victim != null) GameEffects.FloatingText((Vector2)victim.transform.position + Vector2.up * 0.8f, "+1", PixelUI.Yellow);
		}
		// In Classic a destroyed hull only ejects the pilot; that is not a death yet.
		if (victimId == me && kind != KillKind.ShipDown) {
			Deaths++;
			Haptics.Play(Haptics.Strength.Heavy);
		}
	}

	public static void ItemUsed(PowerUpType type) {
		if (!Counting || type == PowerUpType.None) return;
		ItemsUsed++;
		itemCounts.TryGetValue(type, out int count);
		itemCounts[type] = count + 1;
	}

	public static PowerUpType FavouriteItem(out int count) {
		PowerUpType best = PowerUpType.None;
		count = 0;
		foreach (KeyValuePair<PowerUpType, int> pair in itemCounts) {
			if (pair.Value > count) {
				best = pair.Key;
				count = pair.Value;
			}
		}
		return best;
	}

	public static string ItemName(PowerUpType type) {
		return type switch {
			PowerUpType.Lazer => "Laser",
			PowerUpType.Repair => "Repair kit",
			PowerUpType.None => "none",
			_ => type.ToString()
		};
	}

	// The first title that fits, best first, and a few words on why.
	public static string Title(out string reason) {
		if (Kills >= 3 && Deaths == 0) { reason = "3 or more kills without going down"; return "UNTOUCHABLE"; }
		if (Shots >= 8 && Accuracy >= 0.45f) { reason = "almost half your shots hit"; return "SHARPSHOOTER"; }
		if (Kills >= 4) { reason = "4 or more kills"; return "HUNTER"; }
		if (Deaths == 0 && Shots > 0) { reason = "nobody took you out"; return "SURVIVOR"; }
		if (ItemsUsed >= 3) { reason = "used 3 or more items"; return "GADGETEER"; }
		if (Shots >= 40) { reason = "40 or more shots fired"; return "TRIGGER HAPPY"; }
		if (Kills > Deaths) { reason = "more kills than deaths"; return "ACE PILOT"; }
		reason = "keep flying, it gets easier";
		return "ROOKIE";
	}
}

// Feeds MatchStats from match events and watches the local player's item. MatchManager adds this.
public class MatchStatsTracker : MonoBehaviour {
	private static MatchPhase? lastPhase;
	private PowerUpType lastHeld;

	private void OnEnable() {
		MatchManager.KillHappened += MatchStats.Kill;
		MatchManager.StateChanged += OnStateChanged;
	}

	private void OnDisable() {
		MatchManager.KillHappened -= MatchStats.Kill;
		MatchManager.StateChanged -= OnStateChanged;
	}

	private static bool lastMatchOver;

	// The editor keeps static values between Play sessions in this project (domain reload is off).
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics() {
		lastMatchOver = false;
		lastPhase = null;
	}

	private static void OnStateChanged(MatchSnapshot snapshot) {
		// The match just ended on this device: keep this player's result in the local history (FR-25).
		if (snapshot.matchOver && !lastMatchOver) RecordResult(snapshot);
		lastMatchOver = snapshot.matchOver;

		// A new match starts: Quick Match every time, Classic only on round 1 (later rounds keep adding up).
		bool starting = snapshot.phase == MatchPhase.Playing && lastPhase != MatchPhase.Playing;
		if (starting && (snapshot.mode == MatchMode.QuickMatch || snapshot.round <= 1)) MatchStats.Reset();
		lastPhase = snapshot.phase;
	}

	// An item that leaves the hand of a living ship was used.
	private void Update() {
		PowerUpType held = ItemSystem.GetLocalHeld();
		if (held == lastHeld) return;

		if (lastHeld != PowerUpType.None && held == PowerUpType.None && LocalShipAlive()) MatchStats.ItemUsed(lastHeld);
		lastHeld = held;
	}

	private static void RecordResult(MatchSnapshot snapshot) {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening) return;
		ulong me = nm.LocalClientId;

		int score = snapshot.ScoreOf(me);
		int placement = 1, humans = 0;
		for (int i = 0; i < snapshot.playerIds.Length; i++) {
			if (!Bots.IsBot(snapshot.playerIds[i])) humans++;
			if (snapshot.playerIds[i] != me && i < snapshot.kills.Length && snapshot.kills[i] > score) placement++;
		}

		bool online = LobbyManager.Instance != null && LobbyManager.Instance.GetJoinedLobby() != null;
		MapCatalog.MapInfo map = MapCatalog.FindByScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

		MatchHistory.Add(new MatchHistory.Record {
			matchId = Guid.NewGuid().ToString(),
			playedAtUtc = DateTime.UtcNow.ToString("o"),
			mode = snapshot.mode.ToString(),
			map = map != null ? map.displayName : UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,
			connection = online ? "ONLINE" : humans > 1 ? "LAN" : "VS BOTS",
			players = snapshot.playerIds.Length,
			placement = placement,
			won = snapshot.winnerId == me,
			score = score,
			kills = MatchStats.Kills,
			deaths = MatchStats.Deaths,
			accuracy = Mathf.RoundToInt(MatchStats.Accuracy * 100f),
			uploaded = false
		});
	}

	private static bool LocalShipAlive() {
		NetworkManager nm = NetworkManager.Singleton;
		if (nm == null || !nm.IsListening || nm.LocalClient == null || nm.LocalClient.PlayerObject == null) return false;
		ShipController ship = nm.LocalClient.PlayerObject.GetComponent<ShipController>();
		return ship != null && ship.health != null && !ship.health.IsDead;
	}
}
