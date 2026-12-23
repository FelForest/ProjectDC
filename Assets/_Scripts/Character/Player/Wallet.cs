using System;

public sealed class Wallet
{
    public int Currency { get; private set; }

    public event Action<int> OnCurrencyChanged;

    public void Add(int amount)
    {
        if (amount <= 0 || Currency == int.MaxValue)
        {
            return;
        }

        Currency = (int)Math.Min(
            (long)Currency + amount,
            int.MaxValue);

        OnCurrencyChanged?.Invoke(Currency);
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || Currency < amount)
        {
            return false;
        }

        Currency -= amount;

        OnCurrencyChanged?.Invoke(Currency);

        return true;
    }
}
