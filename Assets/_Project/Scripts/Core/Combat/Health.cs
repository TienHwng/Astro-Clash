using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour, IDamageable {
	public int MaxHealth { get; private set; }
	public NetworkVariable<int> CurrentHealth = new NetworkVariable<int>(
		0,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);
	public bool IsDead => CurrentHealth.Value <= 0;

	// A shield absorbs the next hit completely, then breaks.
	public NetworkVariable<bool> HasShield = new NetworkVariable<bool>(
		false,
		NetworkVariableReadPermission.Everyone,
		NetworkVariableWritePermission.Server
	);

	public delegate void HealthChangedDelegate(int currentHealth, int prevHealth);
	public delegate void DiedDelegate(ulong killerId);

	public event HealthChangedDelegate OnHealthChanged;
	public event DiedDelegate OnDied;

	public void Init(int maxHealth) {
		MaxHealth = maxHealth;

		if (!IsServer) return;
		CurrentHealth.Value = MaxHealth;
	}

	public override void OnNetworkSpawn() {
		CurrentHealth.OnValueChanged += HandleHealthChanged;
	}

	public override void OnNetworkDespawn() {
		base.OnNetworkDespawn();
		CurrentHealth.OnValueChanged -= HandleHealthChanged;
	}

	private void HandleHealthChanged(int prev, int current) {
		// Chạy trên mọi client khi máu giảm, nên ai cũng nghe được tiếng trúng đạn
		if (current < prev && AudioManager.Instance != null) AudioManager.Instance.PlayHit(transform.position);

		OnHealthChanged?.Invoke(current, prev);
	}

	public void TakeDamage(int amount, ulong dealerId) {
		if (!IsServer || IsDead) return;

		if (HasShield.Value) {
			HasShield.Value = false;
			return;
		}

		Debug.Log($"Taking damage: {amount} from dealer {dealerId}");
		int newHealth = VerifyHealth(CurrentHealth.Value - amount);
		CurrentHealth.Value = newHealth;

		if (IsDead) OnDied?.Invoke(dealerId);
	}

	public void GrantShield() {
		if (!IsServer || IsDead) return;
		HasShield.Value = true;
	}

	public void Heal(int amount) {
		if (!IsServer || IsDead) return;

		int newHealth = VerifyHealth(CurrentHealth.Value + amount);
		CurrentHealth.Value = newHealth;
	}

	private int VerifyHealth(int health) {
		if (health < 0) health = 0;
		if (health > MaxHealth) health = MaxHealth;
		return health;
	}
}
