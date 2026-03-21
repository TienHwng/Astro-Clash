using UnityEngine;

public enum PowerUpType {
	Shield,
	Mine,
	Lazer,
	Missile,
	Clone
}

public enum PowerUpTriggerType {
	Instant,
	Activated,
}

[CreateAssetMenu(fileName = "PowerUpSO", menuName = "Scriptable Objects/Power Up")]
public class PowerUpSO : ScriptableObject {
	[Title("Power Up Settings")]
	[SerializeField] private GameObject prefab;

	public void StorePowerUp(ShipPowerUpInventory inventory) {
		if (prefab == null) {
			Debug.LogWarning($"PowerUpSO '{name}' has no prefab assigned.");
			return;
		}
	}
}
