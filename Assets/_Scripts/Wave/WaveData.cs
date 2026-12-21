using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Data/WaveData")]
public sealed class WaveData : ScriptableObject
{
    [field: SerializeField, Min(0)]
    public int Cost { get; private set; }

    [field: SerializeField]
    public List<SpawnGroupData> Groups { get; private set; } = new();
}

[Serializable]
public sealed class SpawnGroupData
{
    // 첫 그룹은 1턴 고정. 이후 그룹은 이전 그룹의 예정 턴을 기준으로 한다.
    [field: SerializeField, Min(0)]
    public int TurnDelay { get; private set; }

    [field: SerializeField]
    public List<EnemySpawnData> Enemies { get; private set; } = new();
}

[Serializable]
public struct EnemySpawnData
{
    public EnemyData enemy;

    [Min(1)]
    public int count;
}
