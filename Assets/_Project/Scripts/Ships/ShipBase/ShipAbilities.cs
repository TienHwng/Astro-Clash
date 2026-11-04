using UnityEngine;

public class ShipAbilities : MonoBehaviour {
	private ShipController player;

	[Title("Abilities")]
	public ShipArcDash arcDash;

	public void Init(ShipController owner) {
		this.player = owner;
		arcDash?.Init(owner, owner.GetComponent<ShipNetwork>());
	}

	// Server-side tick
	public void Tick() {
		arcDash?.Tick();
	}

	public void FixedTick() {
		arcDash?.FixedTick();
	}
}
