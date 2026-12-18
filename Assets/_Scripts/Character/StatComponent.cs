using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class StatComponent : MonoBehaviour
{
    private readonly Dictionary<Type, StatBase> stats = new();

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
                Debug.LogWarning($"중복 스탯은 첫 설정만 사용합니다. {stat.GetType().Name}", this);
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
