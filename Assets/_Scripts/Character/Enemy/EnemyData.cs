using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Data/EnemyData")]
public class EnemyData : CharacterStatData
{
    [field: SerializeField] public Enemy Prefab { get; private set; }
    
    [field: SerializeField] public float AttackRange { get; private set; }
    [field: SerializeField] public int AttackDamage {get; private set; }
    [field: SerializeField] public float MoveDistance { get; private set; }
    [field: SerializeField] public float MoveSpeed { get; private set; }
    
    [Header("재화 드랍")]
    [field: SerializeField] public int CurrencyMin { get; private set; }
    [field: SerializeField] public int CurrencyMax { get; private set; }
}
