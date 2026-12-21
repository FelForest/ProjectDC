using System;
using System.Collections.Generic;

public sealed class EnemySpawnInfo : IEnhanceable
{
    private readonly Random random;
    private readonly List<IEnhanceable> enhanceTargets = new();

    public EnemyData Data { get; }
    public HealthStatData Health { get; }
    public IReadOnlyList<StatDataBase> Stats { get; }

    public EnemySpawnInfo(EnemyData data, Random random)
    {
        if (data == null || data.CharacterData == null || data.CharacterData.Health == null)
        {
            throw new ArgumentException("몬스터의 기본 스탯 설정이 필요합니다.", nameof(data));
        }

        this.random = random ?? throw new ArgumentNullException(nameof(random));
        Data = data;
        var characterData = data.CharacterData;
        Health = (HealthStatData)characterData.Health.Copy();
        enhanceTargets.Add(Health);

        var stats = new List<StatDataBase>(characterData.Stats.Count);
        foreach (var stat in characterData.Stats)
        {
            if (stat == null)
            {
                continue;
            }

            var copy = stat.Copy();
            stats.Add(copy);
            if (copy is IEnhanceable target)
            {
                enhanceTargets.Add(target);
            }
        }

        Stats = stats.AsReadOnly();
        BudgetDistributor.Shuffle(enhanceTargets, random);
    }

    public int Enhance(int budget)
    {
        return BudgetDistributor.Distribute(enhanceTargets, budget, random);
    }
}
