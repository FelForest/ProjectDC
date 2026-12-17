using System.Collections.Generic;
using SerializeReferenceEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Data/EnemyData")]
public class EnemyData : CharacterStatData
{
    [field: SerializeField] public EnemyType Role { get; private set; }
    [field: SerializeField] public Enemy Prefab { get; private set; }

    [SerializeReference, SR] private List<StatDataBase> stats = new()
    {
        new AttackStatData(),
        new MovementStatData(),
        new HealthStatData(10)
    };

    public override IReadOnlyList<StatDataBase> Stats => stats;

    [Header("재화 드랍")]
    [field: SerializeField] public int CurrencyMin { get; private set; }
    [field: SerializeField] public int CurrencyMax { get; private set; }
}
