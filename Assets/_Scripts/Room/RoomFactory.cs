using System;
using System.Collections.Generic;

public sealed class RoomFactory
{
    private readonly Dictionary<RoomType, Func<RoomBase>> _creators = new();

    public void Register<T>(RoomType type) where T : RoomBase, new()
    {
        _creators.Add(type, () => new T());
    }

    public bool TryCreate(RoomInfo info, out RoomBase room)
    {
        if (!_creators.TryGetValue(info.Type, out var create))
        {
            room = null;
            return false;
        }

        room = create();
        room.Setup(info);
        return true;
    }
}
