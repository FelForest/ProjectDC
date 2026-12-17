using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

[System.Serializable]
public sealed class MoveToTargetAction : IEnemyAction
{
    private float stoppingDistance;

    public void SetStoppingDistance(float distance)
    {
        stoppingDistance = Mathf.Max(0f, distance);
    }

    public async UniTask<bool> Execute(Enemy instigator, Character target, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var movement = instigator.Movement;
        var stat = movement?.GetMovementStat();
        if (stat == null || stat.MoveDistance <= 0f || stat.MoveSpeed <= 0f)
        {
            return true;
        }

        Vector2 start = instigator.transform.position;
        Vector2 delta = (Vector2)target.transform.position - start;
        float gap = Mathf.Max(0f, delta.magnitude - stoppingDistance);
        float distance = Mathf.Min(gap, stat.MoveDistance);
        if (distance <= 0f)
        {
            return true;
        }

        await movement.MoveTo(start + delta.normalized * distance, token);
        return gap >= stat.MoveDistance;
    }
}
