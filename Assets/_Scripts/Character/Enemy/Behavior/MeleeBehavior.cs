using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MeleeBehavior : EnemyBehavior
{
    [SerializeField] private AttackAction attackAction;
    [SerializeField] private MoveAction moveAction;
    
    public override IEnemyAction GetAction(Enemy enemy, Character target, CancellationToken cancellationToken)
    {
        // 상태에 따라 
        IEnemyAction action = attackAction;

        if (CanAction(enemy, target))
        {
            action = attackAction;
        }
        else
        {
            action = moveAction;
        }

        action.Setup(enemy, target);
        
        return action;
    }

    protected override bool CanAction(Enemy enemy, Character target)
    {
        float distance = Vector3.Distance(enemy.transform.position, target.transform.position);

        if (enemy == null)
        {
            Debug.Log("Check");
        }

        return distance < enemy.EnemyStat.AttackRange;
    }
}
