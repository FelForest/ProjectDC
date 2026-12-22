using System;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Room Objects")]
    [SerializeField] private BattleRoomView battleView;
    [SerializeField] private CampRoomView campView;

    [Header("Wave Data")]
    [SerializeField] private List<WaveData> waves = new();

    [Header("Battle Test")]
    [SerializeField] private bool enterBattleOnStart;
    [SerializeField] private int testSeed = 12345;
    [SerializeField, Min(0)] private int testBudget;

    private RoomFactory factory;
    private RoomObject currentRoomObject;

    public RoomBase CurrentRoom { get; private set; }
    public RoomStatus CurrentStatus { get; private set; } = RoomStatus.Ready;
    public event Action<int> OnRoomCompleted;

    private void Awake()
    {
        factory = new RoomFactory(new WaveGenerator(waves));
    }

    private void Start()
    {
        // 독립 전투 테스트용
        if (enterBattleOnStart)
        {
            var info = new RoomInfo(0, testSeed, testBudget, RoomType.Battle);
            TryEnterRoom(info);
        }
    }

    // 입장할 방의 데이터만 생성한다.
    public bool TryEnterRoom(RoomInfo info)
    {
        if (CurrentRoom != null)
        {
            return false;
        }

        if (!factory.TryCreate(info, out var room))
        {
            Debug.LogWarning($"등록되지 않은 방입니다. Id: {info.Id}, Type: {info.Type}");
            return false;
        }

        return TryEnterRoom(room);
    }

    private bool TryEnterRoom(RoomBase room)
    {
        if (room == null || CurrentRoom != null)
        {
            return false;
        }

        var roomObject = GetRoomObject(room);
        if (roomObject == null)
        {
            Debug.LogError($"대응하는 RoomObject가 없습니다. Type: {room.GetType().Name}");
            return false;
        }

        CurrentRoom = room;
        currentRoomObject = roomObject;
        CurrentStatus = RoomStatus.InProgress;
        room.OnCompleted += HandleRoomCompleted;

        try
        {
            currentRoomObject.Setup(room);
            room.Enter();
            return true;
        }
        catch
        {
            if (CurrentRoom == room)
            {
                ExitRoom();
            }
            throw;
        }
    }

    private RoomObject GetRoomObject(RoomBase room)
    {
        return room switch
        {
            BattleRoom => battleView,
            CampRoom => campView,
            _ => null
        };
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
        if (CurrentRoom == null)
        {
            return;
        }

        var room = CurrentRoom;
        room.OnCompleted -= HandleRoomCompleted;

        if (currentRoomObject != null)
        {
            currentRoomObject.Clear();
        }

        currentRoomObject = null;
        CurrentRoom = null;
        CurrentStatus = RoomStatus.Ready;
        room.Exit();
    }

    private void OnDisable()
    {
        ExitRoom();
    }
}
