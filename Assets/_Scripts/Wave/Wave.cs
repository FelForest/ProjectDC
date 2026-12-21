using System.Collections.Generic;

public sealed class Wave
{
    public WaveData Data { get; }
    public int Budget { get; }
    public int RemainingBudget { get; }
    public int EnhancementBudget { get; }
    public int UsedBudget => Budget - RemainingBudget;
    public IReadOnlyList<SpawnGroup> Groups { get; }

    public Wave(WaveData data, int budget, int remainingBudget, List<SpawnGroup> groups)
    {
        Data = data;
        Budget = budget;
        EnhancementBudget = budget - data.Cost;
        RemainingBudget = remainingBudget;
        Groups = groups.AsReadOnly();
    }
}
