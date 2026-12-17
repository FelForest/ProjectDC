using UnityEngine;

public class AttackStat : StatBase
{
    public int AttackDamage { get; private set; }
    public float AttackRange { get; private set; }

    public AttackStat(int attackDamage, float attackRange)
    {
        AttackDamage = Mathf.Max(0, attackDamage);
        AttackRange = Mathf.Max(0, attackRange);
    }

    public void SetAttackDamage(int value)
    {
        AttackDamage = Mathf.Max(0, value);
    }

    public void SetAttackRange(float value)
    {
        AttackRange = Mathf.Max(0, value);
    }
}
