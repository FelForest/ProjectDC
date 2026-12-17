using UnityEngine;

[System.Serializable]
public sealed class DrawStatData : StatDataBase
{
    [SerializeField, Min(0)] private int drawCount = 6;
    [SerializeField, Min(0)] private int maxDrawCount = 10;

    public override StatBase CreateStat()
    {
        return new DrawStat(drawCount, maxDrawCount);
    }
}

public sealed class DrawStat : StatBase
{
    public int DrawCount { get; private set; }
    public int MaxDrawCount { get; }

    public DrawStat(int drawCount, int maxDrawCount)
    {
        DrawCount = drawCount;
        MaxDrawCount = maxDrawCount;
    }

    public void SetDrawCount(int count)
    {
        DrawCount = count;
    }
}
