using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour, IDamageable
{
    public int MaxHealth { get; private set; }
    //public int CurrentHealth { get; private set; }
    public NetworkVariable<int> CurrentHealth = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );
    public bool IsDead => CurrentHealth.Value <= 0;

    public delegate void HealthChangedDelegate(int currentHealth, int prevHealth);
    public delegate void DiedDelegate();

    public event HealthChangedDelegate OnHealthChanged;
    public event DiedDelegate OnDied;

    public void Init(int maxHealth)
    {
        MaxHealth = maxHealth;

        if (!IsServer) return;
        CurrentHealth.Value = MaxHealth;
    }

    public override void OnNetworkSpawn()
    {
        CurrentHealth.OnValueChanged += HandleHealthChanged;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        CurrentHealth.OnValueChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(int prev, int current)
    {
        OnHealthChanged?.Invoke(current, prev);

        if (current <= 0 && prev > 0) OnDied?.Invoke();
    }

    public void TakeDamage(int amount)
    {
        if (!IsServer || IsDead) return;

        CurrentHealth.Value -= amount;
        VerifyHealth();
    }

    public void Heal(int amount)
    {
        if (!IsServer || IsDead) return;

        CurrentHealth.Value += amount;
        VerifyHealth();
    }

    private void VerifyHealth()
    {
        if (CurrentHealth.Value < 0) CurrentHealth.Value = 0;
        if (CurrentHealth.Value > MaxHealth) CurrentHealth.Value = MaxHealth;
    }
}
