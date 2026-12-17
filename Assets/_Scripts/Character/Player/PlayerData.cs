using System.Collections.Generic;
using SerializeReferenceEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : CharacterStatData
{
    [Header("초기 총알 정보")]
    [field: SerializeField] public List<BulletData> Bullets { get; private set; }

    [SerializeReference, SR] private List<StatDataBase> stats = new()
    {
        new DrawStatData(),
        new HealthStatData(20)
    };

    public override IReadOnlyList<StatDataBase> Stats => stats;
}
