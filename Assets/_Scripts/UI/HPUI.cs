
using UnityEngine;

public class HPUI : MonoBehaviour
{
    protected int MaxHealth;
    protected int CurrentHealth;
    
    void ChangeMaxHealth(int maxHealth)
    {
        MaxHealth = maxHealth;
        UpdateHP();
    }

    void ChangeCurrentHealth(int currentHealth)
    {
        CurrentHealth = currentHealth;
        UpdateHP();
    }

    public void Initialized(HealthComponent healthComponent)
    {
        healthComponent.OnHealthChange += ChangeCurrentHealth;
        healthComponent.OnHealthChangeMax += ChangeMaxHealth;
    }

    protected virtual void UpdateHP()
    {
        
    }
}
