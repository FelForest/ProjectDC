using System;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public RoomBase CurrentRoom { get; private set; }
    public RoomStatus CurrentStatus { get; private set; } = RoomStatus.Ready;
    public event Action<int> OnRoomCompleted;

    // 맵 생성 시 Setup을 마친 방을 전달받는다.
    public bool TryEnterRoom(RoomBase room)
    {
        if (room == null || CurrentRoom != null)
        {
            return false;
        }

        CurrentRoom = room;
        CurrentStatus = RoomStatus.InProgress;
        room.OnCompleted += HandleRoomCompleted;
        try
        {
            room.Enter();
            return true;
        }
        catch
        {
            if (CurrentRoom == room && CurrentStatus == RoomStatus.InProgress)
            {
                ExitRoom();
            }
            throw;
        }
    }

    private void HandleRoomCompleted()
    {
        if (CurrentStatus != RoomStatus.InProgress)
        {
            return;
        }

        CurrentRoom.OnCompleted -= HandleRoomCompleted;
        CurrentStatus = RoomStatus.Cleared;
        OnRoomCompleted?.Invoke(CurrentRoom.Info.Id);
    }

    // 완료와 퇴장을 분리해 중도 퇴장 시에는 완료를 통지하지 않는다.
    public void ExitRoom()
    {
        var room = CurrentRoom;
        if (room == null)
        {
            return;
        }

        room.OnCompleted -= HandleRoomCompleted;
        CurrentRoom = null;
        CurrentStatus = RoomStatus.Ready;
        room.Exit();
    }

    private void OnDestroy()
    {
        ExitRoom();
    }
}
