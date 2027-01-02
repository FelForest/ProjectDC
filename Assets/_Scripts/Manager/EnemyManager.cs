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
    private EnemySpawner spawner;
    private Wave wave;
    private System.Random random;
    private int nextGroupIndex;

    public event Action<Enemy> OnEnemyKilled;
    public event Action OnAllEnemiesDefeated;
    public int Count => living.Count;
    public bool HasPendingGroups => wave != null && nextGroupIndex < wave.Groups.Count;
    public bool IsAllDefeated => living.Count == 0 && !HasPendingGroups;

    public EnemyManager(PlayerObject player, EnemyCreator creator)
    {
        this.player = player;
        this.creator = creator;
    }

    public void SetupWave(Wave wave, EnemySpawner spawner, int seed)
    {
        this.wave = wave ?? throw new ArgumentNullException(nameof(wave));
        this.spawner = spawner != null ? spawner : throw new ArgumentNullException(nameof(spawner));
        random = new System.Random(seed);
        nextGroupIndex = 0;
    }

    public void SpawnForTurn(int currentTurn)
    {
        if (!HasPendingGroups)
        {
            return;
        }

        var group = wave.Groups[nextGroupIndex];
        if (currentTurn < group.SpawnTurn && living.Count > 0)
        {
            return;
        }

        // 조기 등장해도 다음 그룹의 예정 턴은 변경하지 않는다.
        int first = living.Count;
        try
        {
            spawner.Spawn(group, this, random);
            nextGroupIndex++;
        }
        catch
        {
            for (int i = living.Count - 1; i >= first; i--)
            {
                Enemy enemy = living[i];
                living.RemoveAt(i);
                enemy.OnDeath -= ReportDeath;
                enemy.Release();
            }
            throw;
        }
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
        OnEnemyKilled?.Invoke(enemy);

        if (IsAllDefeated)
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
