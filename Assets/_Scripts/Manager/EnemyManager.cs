using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public sealed class EnemyManager : IDisposable
{
    private readonly List<Enemy> living = new();
    private readonly EnemyCreator creator;
    private readonly PlayerObject player;
    public event Action OnAllEnemiesDefeated;
    public int Count => living.Count;

    public EnemyManager(PlayerObject player, EnemyCreator creator)
    {
        this.player = player;
        this.creator = creator;
    }

    public void Spawn(EnemySpawnInfo info, Vector3 position)
    {
        var enemy = creator.Create(info, position);
        living.Add(enemy);
        enemy.OnDeath += ReportDeath;
    }

    private void ReportDeath(Enemy enemy)
    {
        if (!living.Remove(enemy))
        {
            return;
        }
        enemy.OnDeath -= ReportDeath;
        if (living.Count == 0)
        {
            OnAllEnemiesDefeated?.Invoke();
        }
    }

    public UniTask BeforeAct(CancellationToken token)
    {
        return RunPhase(token, enemy => enemy.BeforeAct(token));
    }
    public UniTask Act(CancellationToken token)
    {
        return RunPhase(token, enemy => enemy.Act(player, token));
    }
    public UniTask AfterAct(CancellationToken token)
    {
        return RunPhase(token, enemy => enemy.AfterAct(token));
    }

    private async UniTask RunPhase(CancellationToken token, Func<Enemy, UniTask> run)
    {
        token.ThrowIfCancellationRequested();
        var tasks = new List<UniTask>(living.Count);
        // 턴 시작 효과로 적이 사망하면 목록이 즉시 바뀔 수 있다.
        foreach (var enemy in living.ToArray())
        {
            if (token.IsCancellationRequested)
            {
                break;
            }
            if (enemy != null && !enemy.IsDead)
            {
                tasks.Add(run(enemy));
            }
        }
        await UniTask.WhenAll(tasks);
        token.ThrowIfCancellationRequested();
    }

    public void Dispose()
    {
        // 사망한 적은 애니메이션 완료 시 스스로 반환한다.
        foreach (var enemy in living)
        {
            if (enemy == null)
            {
                continue;
            }
            enemy.OnDeath -= ReportDeath;
            enemy.Release();
        }
        living.Clear();
    }
}
