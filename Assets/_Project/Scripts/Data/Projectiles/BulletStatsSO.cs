using UnityEngine;

[CreateAssetMenu(fileName = "BulletStatsSO", menuName = "Scriptable Objects/BulletStatsSO")]
public class BulletStatsSO : ScriptableObject
{
	[Title("Basic Bullet")]
	[SerializeField] public float speed = 20f;
	[SerializeField] public float lifetime = 2f;

	[SerializeField] public int damageAmount = 1;
}
