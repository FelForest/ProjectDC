using System;
using UnityEngine;

[Serializable]
public sealed class CurrencyDropStatData : StatDataBase
{
    [SerializeField, Min(0)] private int currencyMin;
    [SerializeField, Min(0)] private int currencyMax;

    public override StatBase CreateStat()
    {
        return new CurrencyDropStat(currencyMin, currencyMax);
    }
}

public sealed class CurrencyDropStat : StatBase
{
    public int CurrencyMin { get; }
    public int CurrencyMax { get; }

    public CurrencyDropStat(int currencyMin, int currencyMax)
    {
        CurrencyMin = Mathf.Max(0, currencyMin);
        CurrencyMax = Mathf.Max(CurrencyMin, currencyMax);
    }

    public CurrencyDropContext CreateDropContext()
    {
        return new CurrencyDropContext(CurrencyMin, CurrencyMax);
    }
}
