using System;

public sealed class EconomyManager
{
    private readonly Random currencyRandom;

    public event Action<int> OnCurrencyDropped;

    public EconomyManager(int seed)
    {
        currencyRandom = new Random(seed);
    }

    public void HandleEnemyKilled(Enemy enemy)
    {
        if (!enemy.Stat.TryGetStat<CurrencyDropStat>(out var dropStat))
        {
            return;
        }

        var context = dropStat.CreateDropContext();
        int amount = CalculateCurrencyDrop(context);

        OnCurrencyDropped?.Invoke(amount);
    }

    public int CalculateCurrencyDrop(CurrencyDropContext context)
    {
        if (context.Min == context.Max)
        {
            return context.Min;
        }

        long range = (long)context.Max - context.Min + 1;
        return context.Min + (int)(currencyRandom.NextDouble() * range);
    }
}
