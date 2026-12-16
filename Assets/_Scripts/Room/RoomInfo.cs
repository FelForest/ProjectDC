using System;
using UnityEngine;

public enum RoomType
{
    Unassigned = -1,
    Battle = 0,
    WorkBench = 1,
    Shop = 2,
    Elite = 3,
    Rest = 4,
    Boss = 5,
    Start = 6
}

public enum RoomStatus
{
    Ready,      // 입장 전
    InProgress, // 방 진행 중
    Cleared     // 다음 방으로 이동 가능한 상태
}

// 맵과 방 입장 처리에서 공유하는 고정 정보다. 현재 진행 상태는 별도로 관리한다.
[Serializable]
public struct RoomInfo
{
    [field: SerializeField] public int Id { get; private set; }
    [field: SerializeField] public int Seed { get; private set; }
    [field: SerializeField] public int Budget { get; private set; }
    [field: SerializeField] public RoomType Type { get; private set; }
    [field: SerializeField] public RoomStatus InitialStatus { get; private set; }

    // 층과 호수는 0부터 시작하며, 기존 방 ID 규칙을 유지한다.
    public int Floor => Id / 10;
    public int RoomNumber => Id % 10;
    public bool IsBoss => Type == RoomType.Boss;

    public RoomInfo(int id, int seed, int budget, RoomType type,
        RoomStatus initialStatus = RoomStatus.Ready)
    {
        if (id < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }
        if (budget < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(budget));
        }

        Id = id;
        Seed = seed;
        Budget = budget;
        Type = type;
        InitialStatus = initialStatus;
    }
}
