using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Data/WaveData")]
public sealed class WaveData : ScriptableObject
{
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
