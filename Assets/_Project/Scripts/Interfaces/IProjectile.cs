using UnityEngine;

public interface IProjectile {
	void Init(Vector2 targetPosition, ulong ownerId);
}
