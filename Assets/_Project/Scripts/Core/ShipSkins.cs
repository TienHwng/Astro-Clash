using UnityEngine;

// The ship look the local player picked in the menu, saved on this device.
public static class ShipSkins {
	// Index 5 is the grey ship the prefab uses by default.
	public const int DefaultIndex = 5;

	private const string PrefKey = "ShipSkinIndex";
	private const string ResourceName = "ShipSkins";

	private static ShipSkinDatabaseSO database;

	private static ShipSkinDatabaseSO Database {
		get {
			if (database == null) database = Resources.Load<ShipSkinDatabaseSO>(ResourceName);
			return database;
		}
	}

	public static int Count => Database != null && Database.skins != null ? Database.skins.Length : 0;

	public static int SelectedIndex {
		get => Clamp(PlayerPrefs.GetInt(PrefKey, DefaultIndex));
		set {
			PlayerPrefs.SetInt(PrefKey, Clamp(value));
			PlayerPrefs.Save();
		}
	}

	// The main colour of each ship in Ships.png (red, green, blue, purple, teal, grey), for bullets and trails.
	private static readonly Color32[] Tints = {
		new Color32(0xff, 0x5a, 0x5a, 255),
		new Color32(0x5a, 0xe0, 0x7a, 255),
		new Color32(0x5a, 0x9a, 0xff, 255),
		new Color32(0xc0, 0x7a, 0xff, 255),
		new Color32(0x5a, 0xe0, 0xe6, 255),
		new Color32(0xe8, 0xec, 0xff, 255),
	};

	public static Color TintFor(int index) {
		return Tints[Mathf.Clamp(index, 0, Tints.Length - 1)];
	}

	public static Sprite Get(int index) {
		if (Count == 0) return null;
		return Database.skins[Clamp(index)];
	}

	private static int Clamp(int index) {
		return Count == 0 ? 0 : Mathf.Clamp(index, 0, Count - 1);
	}
}
