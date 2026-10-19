using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : CharacterStatData
{
    [Header("초기 총알 정보")]
    [field: SerializeField] public List<BulletData> Bullets { get; private set; }
    
    [field: SerializeField] public int DrawCount { get; private set; } = 6;
    
    [field: SerializeField] public int MaxDrawCount { get; private set; } = 10;
}