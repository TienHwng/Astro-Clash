using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpDatabase", menuName = "Scriptable Objects/Power Up/Database")]
public class PowerUpDatabaseSO : ScriptableObject {
	[SerializeField] private List<PowerUpSO> powerUpList;

	public PowerUpSO GetByType(PowerUpType type) {
		if (type == PowerUpType.None) return null;
		return powerUpList.Find(p => p.Type == type);
	}
}
