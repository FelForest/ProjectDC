using System;
using TMPro;
using UnityEngine;

// 씬에 남는 것은 UI와 배치 정보뿐이다. 전투 상태는 입장할 때마다 새로 만든다.
public sealed class BattleRoomView : RoomObject
{
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private CartridgeBelt cartridgeBelt;
    [SerializeField] private TextMeshProUGUI turnText;
    [SerializeField] private EnemyCreator enemyCreator;
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private RewardSystem rewards;

    public BattleManager CurrentBattle { get; private set; }
    private BattleRoom room;

    protected override void OnBound(RoomBase room)
    {
        if (room is not BattleRoom battleRoom)
        {
            throw new ArgumentException("BattleRoom만 연결할 수 있습니다.", nameof(room));
        }

        battleRoom.OnBattleRequested += StartBattle;
    }

    protected override void OnUnbound(RoomBase room)
    {
        if (room is BattleRoom battleRoom)
        {
            battleRoom.OnBattleRequested -= StartBattle;
        }

        Close();
    }

    private void StartBattle()
    {
        Open((BattleRoom)Room);
    }

    private void Open(BattleRoom battleRoom)
    {
        if (CurrentBattle != null)
        {
            throw new InvalidOperationException("이미 전투 중입니다.");
        }
        if (spawner == null || !spawner.isActiveAndEnabled)
        {
            throw new InvalidOperationException("EnemySpawner가 연결되지 않았거나 비활성화되어 있습니다.");
        }

        room = battleRoom;
        var battle = new BattleManager(
            playerManager,
            cartridgeBelt,
            enemyCreator,
            room.Info.Seed);
        CurrentBattle = battle;
        battle.Turns.OnTurnChanged += ShowTurn;
        battle.OnVictory += Victory;
        battle.OnDefeat += room.HandleDefeat;

        battle.Enemies.SetupWave(room.Wave, spawner, room.Info.Seed);
        battle.StartBattle();
    }

    // GameScene의 턴 종료 버튼
    public void TurnEnd()
    {
        CurrentBattle?.TurnEnd();
    }

    private void ShowTurn(int turn)
    {
        if (turnText != null)
        {
            turnText.text = $"Current Turn : {turn}";
        }
    }

    private void Victory()
    {
        room.HandleVictory();
        if (rewards == null)
        {
            room.HandleRewardFinished();
            return;
        }
        rewards.OnRewardFinished += room.HandleRewardFinished;
        rewards.SetReward();
    }

    public void RestoreReward()
    {
        if (Room is not BattleRoom battleRoom)
        {
            throw new InvalidOperationException(
                "복원할 전투방이 없습니다.");
        }

        if (rewards == null || rewards != RewardSystem.Instance)
        {
            throw new InvalidOperationException(
                "RewardSystem 연결을 확인해야 합니다.");
        }

        room = battleRoom;
        room.RestoreReward();

        rewards.OnRewardFinished += room.HandleRewardFinished;
    }

    private void Close()
    {
        var battle = CurrentBattle;
        if (battle != null)
        {
            CurrentBattle = null;
            battle.Turns.OnTurnChanged -= ShowTurn;
            battle.OnVictory -= Victory;
            battle.OnDefeat -= room.HandleDefeat;
        }

        if (rewards != null && room != null)
        {
            rewards.OnRewardFinished -= room.HandleRewardFinished;
            rewards.Hide();
        }

        room = null;
        battle?.Dispose();

        if (turnText != null)
        {
            turnText.text = string.Empty;
        }
    }
}
