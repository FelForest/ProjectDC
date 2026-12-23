using System;

public sealed class PlayerHealthViewModel : IDisposable
{
    private readonly HealthStat health;

    public string HealthText { get; private set; }
    public float HealthRatio { get; private set; }

    public event Action OnHealthChanged;

    public PlayerHealthViewModel(HealthStat health)
    {
        this.health = health
            ?? throw new ArgumentNullException(nameof(health));

        UpdateHealth(health.CurrentHealth, health.MaxHealth);

        health.OnHealthChanged += HandleHealthChanged;
    }

    private void HandleHealthChanged(int current, int max)
    {
        UpdateHealth(current, max);
        OnHealthChanged?.Invoke();
    }

    private void UpdateHealth(int current, int max)
    {
        HealthText = $"{current} / {max}";
        HealthRatio = max > 0 ? (float)current / max : 0f;
    }

    public void Dispose()
    {
        health.OnHealthChanged -= HandleHealthChanged;
    }
}
