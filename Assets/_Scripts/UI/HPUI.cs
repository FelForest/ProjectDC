using UnityEngine;

public class HPUI : MonoBehaviour
{
    protected int MaxHealth;
    protected int CurrentHealth;
    private HealthStat health;

    public void Initialized(HealthStat stat)
    {
        Unbind();
        health = stat;
        health.OnHealthChanged += ChangeHealth;
        ChangeHealth(health.CurrentHealth, health.MaxHealth);
    }

    private void ChangeHealth(int current, int max)
    {
        CurrentHealth = current;
        MaxHealth = max;
        UpdateHP();
    }

    private void Unbind()
    {
        if (health != null)
        {
            health.OnHealthChanged -= ChangeHealth;
            health = null;
        }
    }

    private void OnDestroy()
    {
        Unbind();
    }

    protected virtual void UpdateHP()
    {
    }
}
