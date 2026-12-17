using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class BattleManager : IDisposable
{
    private readonly CancellationTokenSource lifetime = new();
    private readonly HealthStat health;
    private readonly Player player;
    private readonly CartridgeBelt belt;
    private bool running;
    private bool started;
    private bool disposed;

    public EnemyManager Enemies { get; }
    public TurnManager Turns { get; }
    public bool IsBattleOver { get; private set; }
    public event Action OnBattleEnd;
    public event Action OnVictory;
    public event Action OnDefeat;

    public BattleManager(Player player, CartridgeBelt belt)
    {
        this.player = player;
        this.belt = belt;
        health = player.Health;
        Enemies = new EnemyManager(player);
        Turns = new TurnManager(player, Enemies, belt);
    }

    public void StartBattle()
    {
        if (started || disposed)
        {
            return;
        }
        if (Enemies.Count == 0)
        {
            throw new InvalidOperationException("전투방에 적이 없습니다.");
        }
        started = true;
        health.OnDeath += Defeat;
        Enemies.OnAllEnemiesDefeated += Victory;
        if (health.IsDead)
        {
            Defeat();
        }
        else
        {
            Run(Turns.Begin).Forget();
        }
    }

    public void TurnEnd()
    {
        if (started && !running && !IsBattleOver)
        {
            Run(Turns.RunTurn).Forget();
        }
    }

    private async UniTask Run(Func<CancellationToken, UniTask> step)
    {
        running = true;
        var token = lifetime.Token;
        try
        {
            await step(token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        finally
        {
            running = false;
        }
    }

    private void Victory()
    {
        Finish(true);
    }
    private void Defeat()
    {
        Finish(false);
    }

    private void Finish(bool victory)
    {
        if (IsBattleOver)
        {
            return;
        }
        Stop();
        OnBattleEnd?.Invoke();
        if (victory)
        {
            OnVictory?.Invoke();
        }
        else
        {
            OnDefeat?.Invoke();
        }
    }

    private void Stop()
    {
        IsBattleOver = true;
        if (health != null)
        {
            health.OnDeath -= Defeat;
        }
        Enemies.OnAllEnemiesDefeated -= Victory;
        lifetime.Cancel();
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }
        disposed = true;
        if (!IsBattleOver)
        {
            Stop();
        }
        Enemies.Dispose();
        if (belt != null)
        {
            belt.ResetBattle();
        }
        if (player != null)
        {
            player.EndBattle();
        }
        lifetime.Dispose();
    }
}
