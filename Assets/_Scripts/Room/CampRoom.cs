using System;

public sealed class CampRoom : RoomBase
{
    private bool isActive;

    public event Action OnCampRequested;

    public override void Enter()
    {
        if (isActive)
        {
            return;
        }

        isActive = true;
        OnCampRequested?.Invoke();
    }

    public void FinishCamp()
    {
        if (!isActive)
        {
            return;
        }

        isActive = false;
        Complete();
    }

    public override void Exit()
    {
        isActive = false;
    }
}
