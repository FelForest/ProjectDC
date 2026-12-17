using SerializeReferenceEditor;
using UnityEngine;

[System.Serializable]
public sealed class MeleeSelector : IEnemyBehaviorSelector
{
    [SerializeReference, SR] private MeleeAttackAction attackAction = new();
    [SerializeReference, SR] private MoveToTargetAction moveToTargetAction = new();

    public IEnemyAction Select(Enemy instigator, Character target)
    {
        if (attackAction == null || !instigator.Stat.TryGetStat<AttackStat>(out var attack))
        {
            return null;
        }

        if (attackAction.CanExecute(instigator, target))
        {
            return attackAction;
        }

        if (moveToTargetAction == null || instigator.Movement == null)
        {
            return null;
        }

        moveToTargetAction.SetStoppingDistance(attack.AttackRange);
        return moveToTargetAction;
    }
}
