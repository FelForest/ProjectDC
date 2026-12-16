using System;

public abstract class RoomBase
{
    public RoomInfo Info { get; private set; }

    public event Action OnCompleted;

    public virtual void Setup(RoomInfo info)
    {
        Info = info;
    }

    public abstract void Enter();

    public abstract void Exit();

    // 각 방이 완료 조건을 판단하고, 진행 상태는 RoomManager가 관리한다.
    protected void Complete()
    {
        OnCompleted?.Invoke();
    }
}
