using System;
using UnityEngine;

[Serializable]
public abstract class StatDataBase
{
    public abstract StatBase CreateStat();
}

[Serializable]
public sealed class AttackStatData : StatDataBase
{
    [SerializeField, Min(0)] private int attackDamage = 5;
    [SerializeField, Min(0)] private float attackRange = 3f;

    public override StatBase CreateStat()
    {
        return new AttackStat(attackDamage, attackRange);
    }
}

[Serializable]
public sealed class MovementStatData : StatDataBase
{
    [SerializeField, Min(0)] private float moveDistance = 3f;
    [SerializeField, Min(0)] private float moveSpeed = 5f;

    public override StatBase CreateStat()
    {
        return new MovementStat(moveDistance, moveSpeed);
    }
}
