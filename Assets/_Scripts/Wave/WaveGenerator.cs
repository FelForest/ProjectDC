using System;
using System.Collections.Generic;

public sealed class WaveGenerator
{
    private readonly IReadOnlyList<WaveData> waves;

    public WaveGenerator(IReadOnlyList<WaveData> waves)
    {
        this.waves = waves ?? throw new ArgumentNullException(nameof(waves));
    }

    public Wave Generate(RoomInfo info)
    {
        var random = new Random(info.Seed);
        var data = SelectWave(info.Budget, random);
        var enemies = CreateEnemies(data, random);
        BudgetDistributor.Shuffle(enemies, random);

        int budget = info.Budget - data.Cost;
        int remaining = BudgetDistributor.Distribute(enemies, budget, random);
        return new Wave(data, info.Budget, remaining, enemies);
    }

    private WaveData SelectWave(int budget, Random random)
    {
        var candidates = new List<WaveData>();
        foreach (var wave in waves)
        {
            if (wave == null || wave.Cost < 0 || wave.Cost > budget || wave.Enemies.Count == 0)
            {
                continue;
            }

            candidates.Add(wave);
        }

        if (candidates.Count == 0)
        {
            throw new InvalidOperationException($"예산 {budget}에 해당하는 WaveData가 없습니다.");
        }

        return candidates[random.Next(candidates.Count)];
    }

    private static List<EnemySpawnInfo> CreateEnemies(WaveData data, Random random)
    {
        var enemies = new List<EnemySpawnInfo>();
        foreach (var spawnData in data.Enemies)
        {
            if (spawnData.enemy == null || spawnData.count <= 0)
            {
                throw new InvalidOperationException($"{data.name}의 몬스터 설정이 올바르지 않습니다.");
            }

            for (int i = 0; i < spawnData.count; i++)
            {
                enemies.Add(new EnemySpawnInfo(spawnData.enemy, random));
            }
        }

        return enemies;
    }
}
