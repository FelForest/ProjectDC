using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class StatContainer
{
    private readonly Dictionary<Type, StatBase> stats = new();

    public StatContainer(CharacterData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        Setup(data.Health, data.Stats);
    }

    public StatContainer(HealthStatData healthData, IReadOnlyList<StatDataBase> definitions)
    {
        Setup(healthData, definitions);
    }

    public int CalculateDamage(int damage)
    {
        return damage;
    }

    public void Setup(HealthStatData healthData, IReadOnlyList<StatDataBase> definitions)
    {
        if (healthData == null)
        {
            throw new ArgumentNullException(nameof(healthData));
        }

        if (definitions == null)
        {
            throw new ArgumentNullException(nameof(definitions));
        }

        stats.Clear();
        stats.Add(typeof(HealthStat), healthData.CreateStat());
        foreach (var definition in definitions)
        {
            if (definition == null)
            {
                continue;
            }

            var stat = definition.CreateStat();
            if (!stats.TryAdd(stat.GetType(), stat))
            {
                Debug.LogWarning($"중복 스탯은 첫 설정만 사용합니다. {stat.GetType().Name}");
            }
        }
    }

    public bool TryGetStat<T>(out T stat) where T : StatBase
    {
        if (stats.TryGetValue(typeof(T), out var value))
        {
            stat = (T)value;
            return true;
        }

        stat = null;
        return false;
    }

    public T GetStat<T>() where T : StatBase
    {
        return (T)stats[typeof(T)];
    }
}
