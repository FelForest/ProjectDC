using System;
using UnityEngine;

[Serializable]
public abstract class StatDataBase
{
    public abstract StatBase CreateStat();

    // 변경 가능한 참조 필드를 추가하는 경우 해당 타입에서 깊은 복사를 구현한다.
    public virtual StatDataBase Copy()
    {
        return (StatDataBase)MemberwiseClone();
    }
}

[Serializable]
public sealed class AttackStatData : StatDataBase, IEnhanceable
{
    [SerializeField, Min(0)] private int attackDamage = 5;
    [SerializeField, Min(0)] private float attackRange = 3f;

    public int Enhance(int budget)
    {
        const int cost = 5;
        int increase = Math.Min(budget / cost, int.MaxValue - attackDamage);
        attackDamage += increase;
        return budget - increase * cost;
    }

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
