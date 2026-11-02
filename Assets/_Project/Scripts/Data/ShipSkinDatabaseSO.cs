using UnityEngine;

// The selectable ship looks, in the order they appear in the menu. Loaded from Resources/ShipSkins.
[CreateAssetMenu(fileName = "ShipSkins", menuName = "Scriptable Objects/Ship Skins", order = 1)]
public class ShipSkinDatabaseSO : ScriptableObject {
	public Sprite[] skins;
}
