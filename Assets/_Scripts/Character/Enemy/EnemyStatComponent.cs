using UnityEngine;

public class EnemyStatComponent : StatComponent
{
    public float AttackRange { get; private set; }
    public int AttackDamage {get; private set; }
    public float MoveDistance { get; private set; }
    public float MoveSpeed { get; private set; }
    
    [Header("재화 드랍")]
    public int CurrencyMin { get; private set; }
    public int CurrencyMax { get; private set; }
    public override void Setup()
    {
        base.Setup();

        EnemyData enemyData = CharacterData as EnemyData;

        if (enemyData != null)
        {
            AttackRange = enemyData.AttackRange;
            AttackDamage = enemyData.AttackDamage;
            MoveDistance = enemyData.MoveDistance;
            MoveSpeed = enemyData.MoveSpeed;
            CurrencyMin = enemyData.CurrencyMin;
            CurrencyMax = enemyData.CurrencyMax;
        }
    }
}
