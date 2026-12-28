using System;
using UnityEngine;

[Serializable]
public sealed class HealthStatData : StatDataBase, IEnhanceable
{
    [SerializeField, Min(1)] private int maxHealth = 10;

    public HealthStatData()
    {
    }

    public HealthStatData(int maxHealth)
    {
        this.maxHealth = maxHealth;
    }

    public int Enhance(int budget)
    {
        int increase = Math.Min(budget, int.MaxValue - maxHealth);
        maxHealth += increase;
        return budget - increase;
    }

    public override StatBase CreateStat()
    {
        return new HealthStat(maxHealth);
    }
}

public sealed class HealthStat : StatBase
{
    public int MaxHealth { get; }
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth == 0;

    public event Action OnDeath;
    public event Action<int, int> OnHealthChanged;

    public HealthStat(int maxHealth)
    {
        MaxHealth = Mathf.Max(0, maxHealth);
        CurrentHealth = MaxHealth;
    }

    public void RestoreHealth(int currentHealth)
    {
        if (currentHealth <= 0 || currentHealth > MaxHealth)
        {
            throw new ArgumentOutOfRangeException(nameof(currentHealth));
        }

        CurrentHealth = currentHealth;
    }

    public bool TakeDamage(int damage)
    {
        if (IsDead || damage <= 0)
        {
            return false;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        bool died = IsDead;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        if (died)
        {
            OnDeath?.Invoke();
        }
        return true;
    }

    public bool Heal(int amount)
    {
        if (IsDead || amount <= 0 || CurrentHealth == MaxHealth)
        {
            return false;
        }

        CurrentHealth += Mathf.Min(amount, MaxHealth - CurrentHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        return true;
    }
}
