using UnityEngine;

// Per-ship effects every machine draws: an exhaust trail of fading pixels while the ship drifts fast
// (it shows where everyone is heading, since ships move by momentum), fading afterimages while it dashes,
// and smoke when a ship is on its last health.
public class ShipFx : MonoBehaviour {
	private const float TrailSpeed = 5f;       // start the trail above this speed
	private const float TrailInterval = 0.035f;
	private const float SmokeInterval = 0.12f;
	private const float AfterimageInterval = 0.04f;

	private ShipNetwork network;
	private ShipController ship;
	private Rigidbody2D body;
	private float nextTrailAt;
	private float nextSmokeAt;
	private float nextAfterimageAt;

	private void Awake() {
		network = GetComponent<ShipNetwork>();
		ship = GetComponent<ShipController>();
		body = GetComponent<Rigidbody2D>();
	}

	private void Update() {
		if (body == null || ship == null || ship.health == null) return;

		Vector2 velocity = body.linearVelocity;
		float speed = velocity.magnitude;
		if (speed > TrailSpeed && Time.time >= nextTrailAt) {
			nextTrailAt = Time.time + TrailInterval;
			Color tint = Color.Lerp(ShipSkins.TintFor(network.SkinIndex), PixelUI.Orange, 0.35f);
			Vector2 behind = body.position - velocity.normalized * 0.45f + Random.insideUnitCircle * 0.08f;
			GameEffects.Pixel(behind, -velocity * 0.05f, tint, 0.35f, Mathf.Lerp(0.1f, 0.18f, Mathf.InverseLerp(TrailSpeed, 18f, speed)));
		}

		bool dashing = ship.abilities != null && ship.abilities.arcDash != null && ship.abilities.arcDash.IsActive;
		if (dashing && Time.time >= nextAfterimageAt && network.BodyRenderer != null && network.BodyRenderer.enabled) {
			nextAfterimageAt = Time.time + AfterimageInterval;
			Color ghost = ShipSkins.TintFor(network.SkinIndex);
			ghost.a = 0.45f;
			GameEffects.Afterimage(network.BodyRenderer, ghost);
		}

		// Last health in Quick Match (Classic always has a single hull point, so no smoke there).
		MatchSnapshot snapshot = MatchManager.LatestSnapshot;
		bool quickMatch = snapshot == null || snapshot.mode == MatchMode.QuickMatch;
		bool lastLife = quickMatch && ship.health.CurrentHealth.Value == 1 && !ship.health.IsPilot.Value;
		if (lastLife && Time.time >= nextSmokeAt) {
			nextSmokeAt = Time.time + SmokeInterval;
			float grey = Random.Range(0.35f, 0.6f);
			Vector2 drift = new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(0.6f, 1.2f));
			GameEffects.Pixel(body.position + Random.insideUnitCircle * 0.25f, drift, new Color(grey, grey, grey, 0.8f), 0.9f, 0.16f);
		}
	}
}
