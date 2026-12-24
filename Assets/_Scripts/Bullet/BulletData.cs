using System.Collections.Generic;
using SerializeReferenceEditor;
using UnityEngine;
using Effects;
using Module;

[CreateAssetMenu(fileName = "BulletData", menuName = "GameData/Bullet")]

public class BulletData : ItemData
{
    // 테스트용 머리, 몸통 색깔 변화
    [field : SerializeField] public Color Head {get; private set;}
    [field: SerializeField] public Color Body {get; private set;}

    [field: SerializeField] public BulletTier Tier { get; private set; }
    [field: SerializeField] public BulletGrade Grade { get; private set; }
    
    [Header("모듈 칸")]
    [field: SerializeField, Range(1, 3)] public int ModuleSlotCount { get; private set; }
    
    [Header("초기 모듈")]
    [field: SerializeField] public ModuleData[]  Modules { get; private set; }
    
    [Header("기본 스탯")]
    [field: SerializeField] public BulletStat Stat { get; private set; }
    
    // 자체 특성 
    
    // 효과
    // ex) 데미지 주기, 힐 하기, 등등
    
}
