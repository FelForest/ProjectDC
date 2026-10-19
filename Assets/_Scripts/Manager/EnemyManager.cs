using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EnemyManager : Singleton<EnemyManager>
{
    public event Action OnAllEnemiesDefeated;

    private readonly List<Enemy> _enemies = new();
    
    // 몬스터 들에게 건내줄 플레이어
    [SerializeField] private Player player;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
    }
    
    public void Register(Enemy enemy)
    {
        _enemies.Add(enemy);
    }

    public void ReportDeath(Enemy enemy)
    {
        _enemies.Remove(enemy);

        if (_enemies.Count == 0)
        {
            OnAllEnemiesDefeated?.Invoke();
            Debug.Log("All Enemies Defeated");
        }
    }

    public async UniTask Behave(CancellationToken token)
    {
        await BeforeAct(token);
        await Act(token);
        await AfterAct(token);
    }
    
    // 몬스터 사전
    private async UniTask BeforeAct(CancellationToken token)
    {
        //Debug.Log("Before Act");
        
        // 각 행동 하고 나서 적등 상태가 달라 질 수 있어서 복사
        List<Enemy> enemies = new(_enemies);
        List<UniTask> tasks = new(enemies.Count);
        
        foreach (Enemy enemy in enemies)
        {
            tasks.Add(enemy.BeforeAct(token));
        }

        await UniTask.WhenAll(tasks);
        
    }
    
    // 몬스터 행동
    private async UniTask Act(CancellationToken token)
    {
        //Debug.Log("Act");
        
        List<Enemy> enemies = new(_enemies);
        List<UniTask> tasks = new(enemies.Count);

        foreach (Enemy enemy in enemies)
        {
            tasks.Add(enemy.Act(player, token));
        }

        await UniTask.WhenAll(tasks);
    }
    
    
    // 몬스터 사후 
    private async UniTask AfterAct(CancellationToken token)
    {
        //Debug.Log("After Act");
        
        List<Enemy> enemies = new(_enemies);
        List<UniTask> tasks = new(enemies.Count);

        foreach (Enemy enemy in enemies)
        {
            tasks.Add(enemy.AfterAct(token));
        }

        await UniTask.WhenAll(tasks);
    }
}
