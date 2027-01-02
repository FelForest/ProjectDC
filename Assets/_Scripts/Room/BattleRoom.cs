using System;

public class BattleRoom : RoomBase
{
    public Wave Wave { get; }

    public BattleRoom(Wave wave)
    {
        Wave = wave ?? throw new ArgumentNullException(nameof(wave));
    }

    private enum Phase
    {
        Inactive,
        Fighting,
        AwaitingReward,
        Defeated,
        Completed
    }

    private Phase _phase;

    public event Action OnBattleRequested;
    public event Action OnDefeated;

    public override void Enter()
    {
        if (_phase != Phase.Inactive)
        {
            return;
        }

        _phase = Phase.Fighting;
        OnBattleRequested?.Invoke();
    }

    public void HandleVictory()
    {
        if (_phase == Phase.Fighting)
        {
            _phase = Phase.AwaitingReward;
        }
    }

    public void RestoreReward()
    {
        if (_phase != Phase.Inactive)
        {
            throw new InvalidOperationException(
                "이미 진행 중인 전투방입니다.");
        }

        _phase = Phase.AwaitingReward;
    }

    public void HandleDefeat()
    {
        if (_phase == Phase.Fighting)
        {
            _phase = Phase.Defeated;
            OnDefeated?.Invoke();
        }
    }

    // 보상을 받거나 건너뛴 경우 모두 같은 경로로 완료한다.
    public void HandleRewardFinished()
    {
        if (_phase != Phase.AwaitingReward)
        {
            return;
        }

        _phase = Phase.Completed;
        Complete();
    }

    public override void Exit()
    {
        _phase = Phase.Inactive;
    }
}
