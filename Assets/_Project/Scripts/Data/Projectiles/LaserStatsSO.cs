using UnityEngine;

[CreateAssetMenu(fileName = "LaserStatsSO", menuName = "Scriptable Objects/LaserStatsSO")]
public class LaserStatsSO : ScriptableObject {
	[Title("Laser Stats")]
	[Range(0f, 50f)] public float maxDistance = 20f;
	[Range(0f, 5f)] public float lifetime = 1f;
	[Range(1, 20)] public int damageAmount = 3;
	[Range(0f, 2f)] public float delay = 0.5f;
}
