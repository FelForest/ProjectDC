using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public sealed class BattleManager : IDisposable
{
    private readonly CancellationTokenSource lifetime = new();
    private readonly PlayerManager playerManager;
    private readonly PlayerObject player;
    private readonly CartridgeBelt belt;
    private readonly EconomyManager economyManager;
    private readonly Wallet wallet;
    private bool running;
    private bool started;
    private bool disposed;

    public EnemyManager Enemies { get; }
    public TurnManager Turns { get; }
    public bool IsBattleOver { get; private set; }
    public event Action OnBattleEnd;
    public event Action OnVictory;
    public event Action OnDefeat;

    public BattleManager(
        PlayerManager playerManager,
        CartridgeBelt belt,
        EnemyCreator enemyCreator,
        int seed)
    {
        if (playerManager == null ||
            playerManager.PlayerObject == null ||
            playerManager.Player == null)
        {
            throw new InvalidOperationException("전투에 필요한 PlayerManager 또는 Player가 연결되지 않았습니다.");
        }
        this.playerManager = playerManager;
        player = playerManager.PlayerObject;
        wallet = playerManager.Player.Wallet;
        this.belt = belt;
        Enemies = new EnemyManager(player, enemyCreator);
        Turns = new TurnManager(player, Enemies, belt);

        // 몬스터 스폰과 재화 추첨에 서로 다른 난수 스트림을 사용한다.
        economyManager = new EconomyManager(seed ^ 0x5F3759DF);
    }

    public void StartBattle()
    {
        if (started || disposed)
        {
            return;
        }
        if (!Enemies.HasPendingGroups)
        {
            throw new InvalidOperationException("전투방에 등장할 적 그룹이 없습니다.");
        }

        // 첫 그룹 생성 실패는 방 입장 호출자에게 동기적으로 전달한다.
        Enemies.SpawnForTurn(Turns.TurnCount);
        started = true;
        playerManager.OnPlayerDead += Defeat;
        Enemies.OnEnemyKilled += economyManager.HandleEnemyKilled;
        economyManager.OnCurrencyDropped += wallet.Add;
        Enemies.OnAllEnemiesDefeated += Victory;
        if (player.IsDead)
        {
            Finish(false);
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
            if (!IsBattleOver && Enemies.IsAllDefeated)
            {
                Finish(true);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
            try
            {
                Dispose();
            }
            finally
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RecoverToTitle(RunLoadStatus.BattleFailed);
                }
            }
        }
        finally
        {
            running = false;
        }
    }

    private void Victory()
    {
        // 발사 중에는 실린더 회전과 챔버 정리가 끝난 뒤 Run에서 승리 처리한다.
        if (Turns.IsPlayerActing)
        {
            return;
        }

        Finish(true);
    }

    private void Defeat(PlayerObject deadPlayer)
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
        playerManager.OnPlayerDead -= Defeat;
        Enemies.OnEnemyKilled -= economyManager.HandleEnemyKilled;
        economyManager.OnCurrencyDropped -= wallet.Add;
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
