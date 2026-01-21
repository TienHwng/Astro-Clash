using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour, IDamageable
{
    public int CurrentHealth { get; private set; }
    public int MaxHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public delegate void HealthChangedDelegate(int currentHealth, int prevHealth);
    public delegate void DiedDelegate();

    public event HealthChangedDelegate OnHealthChanged;
    public event DiedDelegate OnDied;

    public void Init(int maxHealth)
    {
        MaxHealth = maxHealth;
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int amount)
    {
        int prevHealth = CurrentHealth;
        CurrentHealth -= amount;
        VerifyHealth();
        if (CurrentHealth != prevHealth) OnHealthChanged?.Invoke(CurrentHealth, prevHealth);

        if (CurrentHealth <= 0)
        {
            CurrentHealth = 0;
            OnDied?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        int prevHealth = CurrentHealth;
        if (!IsDead) CurrentHealth += amount;
        VerifyHealth();
        if (CurrentHealth != prevHealth) OnHealthChanged?.Invoke(CurrentHealth, prevHealth);
    }

    private void VerifyHealth()
    {
        if (CurrentHealth < 0) CurrentHealth = 0;
        if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
    }
}
