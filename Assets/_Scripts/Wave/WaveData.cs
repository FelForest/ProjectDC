using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveData", menuName = "Data/WaveData")]
public class WaveData : ScriptableObject
{
    // 웨이브 데이터
    
    // 각 몬스터 스팩 넣을 수 있는 리스트
    [field: SerializeField] public List<EnemySpawnData> Enemies { get; private set; }
}

[System.Serializable]
public struct EnemySpawnData
{
    public EnemyData enemy;
    public int count;
}
