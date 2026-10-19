using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MoveAction : MonoBehaviour, IEnemyAction
{
    private Character _target;
    private Enemy _enemy;
    private EnemyStatComponent _stat;

    public async UniTask Execute(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Vector3 direction = (_target.transform.position - _enemy.transform.position).normalized;
        Vector3 targetPosition = _enemy.transform.position + direction * _stat.MoveDistance;
        _enemy.AnimationController.SetMoving(true);
        try
        {
            while (Vector3.Distance(_enemy.transform.position, targetPosition) > 0.01f)
            {
                token.ThrowIfCancellationRequested();
                _enemy.transform.position = Vector3.MoveTowards(_enemy.transform.position, targetPosition, _stat.MoveSpeed * Time.deltaTime);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
            token.ThrowIfCancellationRequested();
            _enemy.transform.position = targetPosition;
        }
        finally
        {
            _enemy.AnimationController.SetMoving(false);
        }
    }

    public void Setup(Enemy enemy, Character target)
    {
        _target = target;
        _enemy = enemy;
        _stat = enemy.EnemyStat;
    }
}
