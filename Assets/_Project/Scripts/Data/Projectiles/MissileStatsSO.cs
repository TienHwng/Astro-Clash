using UnityEngine;

[CreateAssetMenu(fileName = "MissileStatsSO", menuName = "Scriptable Objects/MissileStatsSO")]
public class MissileStatsSO : ScriptableObject {
	[Title("Missile Bullet")]
	[SerializeField] public float rotateSpeed = 200f;
	[SerializeField] public float targetSearchRadius = 15f;
	[SerializeField] public LayerMask targetLayer;

}
