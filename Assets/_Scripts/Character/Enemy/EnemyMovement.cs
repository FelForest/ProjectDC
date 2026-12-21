using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D body;
    private MovementStat stat;
    public event Action<bool> OnMove;

    public void Init(StatContainer stats)
    {
        body = GetComponent<Rigidbody2D>();
        stats.TryGetStat(out stat);
    }

    public MovementStat GetMovementStat()
    {
        return stat;
    }

    public async UniTask MoveTo(Vector2 destination, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        OnMove?.Invoke(true);
        var tween = body.DOMove(destination, stat.MoveSpeed)
            .SetSpeedBased()
            .SetEase(Ease.Linear)
            .SetUpdate(UpdateType.Fixed);
        try
        {
            await UniTask.WaitUntil(() => !tween.IsActive(), cancellationToken: token);
            await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate, token);
        }
        finally
        {
            if (tween.IsActive())
            {
                tween.Kill();
            }
            OnMove?.Invoke(false);
        }
    }
}
