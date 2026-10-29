using UnityEngine;

public enum PowerUpType {
	None,
	Shield,
	Mine,
	Lazer,
	Missile,
	Clone,
	Repair,
	Shockwave,
	SpreadShot,
	BlackHole
}

public enum PowerUpTriggerType {
	Instant,
	Activated,
}

public abstract class PowerUpSO : ScriptableObject {
	[Title("Power-Up Info")]
	[ReadOnly] public abstract PowerUpType Type { get; }
	[ReadOnly] public abstract PowerUpTriggerType TriggerType { get; }

	[Title("Visuals")]
	public Sprite Icon;
	public Color Color = Color.white;

	public abstract void Trigger(ShipNetwork ship);
}
