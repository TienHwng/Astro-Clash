using System.Collections;
using Unity.Netcode;
using UnityEngine;

public abstract class PowerUpBase : NetworkBehaviour {
	[SerializeField] protected PowerUpSO so;
	[SerializeField] protected float duration = 5f;

	protected ShipNetwork ownerShip;
	protected ulong ownerClientId;
}
