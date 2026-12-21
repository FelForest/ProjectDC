using System.Collections.Generic;

public sealed class Wave
{
    public WaveData Data { get; }
    public int Budget { get; }
    public int RemainingBudget { get; }
    public int EnhancementBudget { get; }
    public int UsedBudget => Budget - RemainingBudget;
    public IReadOnlyList<EnemySpawnInfo> Enemies { get; }

    public Wave(WaveData data, int budget, int remainingBudget, List<EnemySpawnInfo> enemies)
    {
        Data = data;
        Budget = budget;
        EnhancementBudget = budget - data.Cost;
        RemainingBudget = remainingBudget;
        Enemies = enemies.AsReadOnly();
    }
}
