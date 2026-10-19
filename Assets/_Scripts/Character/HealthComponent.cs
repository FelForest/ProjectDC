using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public event Action<int> OnHealthChange;
    public event Action OnDeath;
    public event Action<int> OnHealthChangeMax;
    
    private int _currentHealth;
    private int _maxHealth;

    public int CurrentHealth
    {
        get => _currentHealth;
        private set
        {
            int clampedValue = Mathf.Clamp(value, 0, _maxHealth);
            
            if (clampedValue == _currentHealth)
            {
                return;
            }
            
            _currentHealth = clampedValue;

            OnHealthChange?.Invoke(_currentHealth);
            
            if (_currentHealth == 0)
            {
                OnDeath?.Invoke();
            }
        }
    }

    public void Initialize(int health)
    {
        _maxHealth = health;
        OnHealthChangeMax?.Invoke(health);
        CurrentHealth = health;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
    }
}
