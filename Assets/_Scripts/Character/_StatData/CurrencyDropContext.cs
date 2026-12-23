public readonly struct CurrencyDropContext
{
    public int Min { get; }
    public int Max { get; }

    public CurrencyDropContext(int min, int max)
    {
        Min = min;
        Max = max;
    }
}
