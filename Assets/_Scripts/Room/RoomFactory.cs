using System;
using System.Collections.Generic;

public sealed class RoomFactory
{
    private readonly Dictionary<RoomType, Func<RoomInfo, RoomBase>> _creators = new();
    private readonly WaveGenerator waveGenerator;

    public RoomFactory(WaveGenerator waveGenerator)
    {
        this.waveGenerator = waveGenerator ?? throw new ArgumentNullException(nameof(waveGenerator));
        Register(RoomType.Battle, CreateBattleRoom);
        Register(RoomType.Elite, CreateBattleRoom);
        Register(RoomType.Boss, CreateBattleRoom);

        Register(RoomType.Rest, _ => new CampRoom());
    }

    public void Register(RoomType type, Func<RoomInfo, RoomBase> creator)
    {
        _creators.Add(type, creator);
    }

    private BattleRoom CreateBattleRoom(RoomInfo info)
    {
        return new BattleRoom(waveGenerator.Generate(info));
    }

    public bool TryCreate(RoomInfo info, out RoomBase room)
    {
        if (!_creators.TryGetValue(info.Type, out var create))
        {
            room = null;
            return false;
        }

        room = create(info);
        room.Setup(info);
        return true;
    }
}
