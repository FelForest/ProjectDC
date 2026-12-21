using System;
using System.Threading;
using Cysharp.Threading.Tasks;

// 전투 한 번에만 존재한다. 턴 입력은 BattleManager가 직렬화한다.
public sealed class TurnManager
{
    private readonly PlayerObject player;
    private readonly EnemyManager enemies;
    private readonly CartridgeBelt belt;

    public int TurnCount { get; private set; }
    public bool IsPlayerActing { get; private set; }
    public event Action<int> OnTurnChanged;

    public TurnManager(PlayerObject player, EnemyManager enemies, CartridgeBelt belt)
    {
        this.player = player;
        this.enemies = enemies;
        this.belt = belt;
    }

    public async UniTask Begin(CancellationToken token)
    {
        player.BeginBattle(token);
        OnTurnChanged?.Invoke(TurnCount);
        if (belt != null)
        {
            await belt.FillCartridgeSlots(token);
        }
    }

    public async UniTask RunTurn(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        IsPlayerActing = true;
        try
        {
            await player.Behave(token);
        }
        finally
        {
            IsPlayerActing = false;
        }

        token.ThrowIfCancellationRequested();
        if (enemies.Count == 0)
        {
            return;
        }

        await enemies.BeforeAct(token);
        await enemies.Act(token);
        await enemies.AfterAct(token);
        token.ThrowIfCancellationRequested();

        TurnCount++;
        OnTurnChanged?.Invoke(TurnCount);
        if (belt != null)
        {
            await belt.FillCartridgeSlots(token);
        }
    }
}
