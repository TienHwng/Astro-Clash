using UnityEngine;

public enum ProjectileType {
	Basic,
	Laser,
	Missile
}

[CreateAssetMenu(fileName = "ProjectileDatabase", menuName = "Scriptable Objects/Projectile Database")]
public class ProjectileDatabaseSO : ScriptableObject {
	public GameObject BasicBullet;
	public GameObject Laser;
	public GameObject Missile;

	public GameObject GetProjectilePrefab(ProjectileType type) {
		return type switch {
			ProjectileType.Basic => BasicBullet,
			ProjectileType.Laser => Laser,
			ProjectileType.Missile => Missile,
			_ => null
		};
	}
}
