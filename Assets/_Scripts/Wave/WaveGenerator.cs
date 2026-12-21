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
        var groups = new List<SpawnGroup>(data.Groups.Count);
        var allEnemies = new List<EnemySpawnInfo>();
        int spawnTurn = 1;

        for (int i = 0; i < data.Groups.Count; i++)
        {
            var group = data.Groups[i];
            if (group == null || group.Enemies.Count == 0)
            {
                throw new InvalidOperationException($"{data.name}의 {i + 1}번째 그룹이 비어 있습니다.");
            }

            if (i > 0)
            {
                if (group.TurnDelay < 1)
                {
                    throw new InvalidOperationException($"{data.name}의 {i + 1}번째 그룹 등장 간격은 1턴 이상이어야 합니다.");
                }
                spawnTurn = checked(spawnTurn + group.TurnDelay);
            }

            var enemies = CreateEnemies(group, random);
            BudgetDistributor.Shuffle(enemies, random);
            groups.Add(new SpawnGroup(spawnTurn, enemies));
            allEnemies.AddRange(enemies);
        }

        int budget = info.Budget - data.Cost;
        int remaining = BudgetDistributor.Distribute(allEnemies, budget, random);
        return new Wave(data, info.Budget, remaining, groups);
    }

    private WaveData SelectWave(int budget, Random random)
    {
        var candidates = new List<WaveData>();
        foreach (var wave in waves)
        {
            if (wave == null || wave.Cost < 0 || wave.Cost > budget || wave.Groups.Count == 0)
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

    private static List<EnemySpawnInfo> CreateEnemies(SpawnGroupData group, Random random)
    {
        var enemies = new List<EnemySpawnInfo>();
        foreach (var spawnData in group.Enemies)
        {
            if (spawnData.enemy == null || spawnData.count <= 0)
            {
                throw new InvalidOperationException("그룹의 몬스터 설정이 올바르지 않습니다.");
            }

            for (int i = 0; i < spawnData.count; i++)
            {
                enemies.Add(new EnemySpawnInfo(spawnData.enemy, random));
            }
        }

        return enemies;
    }
}
