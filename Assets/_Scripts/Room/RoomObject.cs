using System;
using UnityEngine;

public class RoomObject : MonoBehaviour
{
    public RoomBase Room { get; private set; }

    // 맵에서 이미 초기화한 방을 씬 오브젝트에 연결한다.
    public void Setup(RoomBase room)
    {
        if (room == null)
        {
            throw new ArgumentNullException(nameof(room));
        }

        if (Room == room)
        {
            return;
        }

        Clear();
        Room = room;
        try
        {
            OnBound(room);
        }
        catch
        {
            Clear();
            throw;
        }
    }

    public void Clear()
    {
        if (Room == null)
        {
            return;
        }

        var previousRoom = Room;
        Room = null;
        OnUnbound(previousRoom);
    }

    protected virtual void OnBound(RoomBase room)
    {
    }

    protected virtual void OnUnbound(RoomBase room)
    {
    }

    protected virtual void OnDestroy()
    {
        Clear();
    }
}
