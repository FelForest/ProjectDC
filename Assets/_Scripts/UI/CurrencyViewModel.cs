using System;
using System.Globalization;

public sealed class CurrencyViewModel : IDisposable
{
    private readonly Wallet wallet;

    public string CurrencyText { get; private set; }

    public event Action<string> OnCurrencyTextChanged;

    public CurrencyViewModel(Wallet wallet)
    {
        this.wallet = wallet
            ?? throw new ArgumentNullException(nameof(wallet));

        CurrencyText = FormatCurrency(wallet.Currency);
        wallet.OnCurrencyChanged += HandleCurrencyChanged;
    }

    private void HandleCurrencyChanged(int amount)
    {
        CurrencyText = FormatCurrency(amount);
        OnCurrencyTextChanged?.Invoke(CurrencyText);
    }

    private string FormatCurrency(int amount)
    {
        return amount.ToString("N0", CultureInfo.InvariantCulture);
    }

    public void Dispose()
    {
        wallet.OnCurrencyChanged -= HandleCurrencyChanged;
    }
}
