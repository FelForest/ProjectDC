using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public sealed class EnemyManager : IDisposable
{
    private readonly List<Enemy> living = new();
    private readonly List<Enemy> spawned = new();
    private readonly Player player;
    public event Action OnAllEnemiesDefeated;
    public int Count => living.Count;

    public EnemyManager(Player player)
    {
        this.player = player;
    }

    public void Spawn(Enemy template, Vector3 position)
    {
        var enemy = UnityEngine.Object.Instantiate(template, position, template.transform.rotation);
        spawned.Add(enemy);
        living.Add(enemy);
        enemy.OnDeath += ReportDeath;
        enemy.gameObject.SetActive(true);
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
        foreach (var enemy in spawned)
        {
            if (enemy == null)
            {
                continue;
            }
            enemy.OnDeath -= ReportDeath;
            enemy.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(enemy.gameObject);
        }
        living.Clear();
        spawned.Clear();
    }
}
