using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Effects;
using SerializeReferenceEditor;
using UnityEngine;

[System.Serializable]
public sealed class MeleeAttackAction : IEnemyAction
{
    [SerializeReference, SR] private List<Effect> effects = new() { new AttackDamage() };

    public bool CanExecute(Enemy instigator, Character target)
    {
        float distance = Vector2.Distance(instigator.transform.position, target.transform.position);
        return distance <= instigator.Stat.GetStat<AttackStat>().AttackRange + 0.0001f;
    }

    public async UniTask<bool> Execute(Enemy instigator, Character target, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var animation = instigator.AnimationController;
        bool applied = false;

        void ApplyEffects()
        {
            if (applied || token.IsCancellationRequested || instigator == null || instigator.IsDead || target == null)
            {
                return;
            }

            applied = true;
            foreach (var effect in effects)
            {
                if (token.IsCancellationRequested || instigator.IsDead || target == null)
                {
                    break;
                }
                effect?.Execute(target, instigator);
            }
        }

        animation.OnActionTiming += ApplyEffects;
        try
        {
            // 상태 진입에 성공한 공격만 누락된 타격 이벤트를 보완한다.
            if (await animation.PlayAttack(token))
            {
                ApplyEffects();
            }
        }
        finally
        {
            animation.OnActionTiming -= ApplyEffects;
        }
        return true;
    }
}
