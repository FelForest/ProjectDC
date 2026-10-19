using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Effects;
using UnityEngine;

public class AttackAction : MonoBehaviour, IEnemyAction
{
    private readonly List<Effect> _effects = new();
    private EffectContext _context;
    private CancellationToken _actionToken;
    private Enemy _enemy;
    private bool _isAttacking;

    public async UniTask Execute(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        _actionToken = token;
        _isAttacking = true;
        try
        {
            await _enemy.AnimationController.PlayAttack(token);
        }
        finally
        {
            _isAttacking = false;
        }
    }

    public void Setup(Enemy enemy, Character target)
    {
        _enemy = enemy;
        _effects.Clear();
        _effects.Add(new Damage(enemy.EnemyStat.AttackDamage));
        _context = new EffectContext
        {
            Target = target,
            Instigator = enemy,
            Effects = _effects
        };
    }

    // Existing Attack animation events still apply gameplay damage here.
    public void Attack()
    {
        if (!_isAttacking || _actionToken.IsCancellationRequested || _enemy == null || _enemy.IsDead)
        {
            return;
        }
        _context.Target.ApplyEffect(_context);
    }
}
