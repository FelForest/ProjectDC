using System;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [SerializeField] private BattleRoomView battleView;
    [SerializeField] private bool enterBattleOnStart;
    private readonly RoomFactory factory = new();

    private void Awake()
    {
        factory.Register<BattleRoom>(RoomType.Battle);
        factory.Register<BattleRoom>(RoomType.Elite);
        factory.Register<BattleRoom>(RoomType.Boss);
    }

    private void Start()
    {
        // 독립 전투 테스트 씬에서만 사용한다.
        if (enterBattleOnStart)
        {
            TryEnterRoom(new RoomInfo(0, 0, 0, RoomType.Battle));
        }
    }

    public bool TryEnterRoom(RoomInfo info)
    {
        return factory.TryCreate(info, out var room) && TryEnterRoom(room);
    }

    private void StartBattle()
    {
        if (battleView == null)
        {
            throw new InvalidOperationException("BattleRoomView가 연결되지 않았습니다.");
        }
        battleView.Open((BattleRoom)CurrentRoom);
    }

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
            if (room is BattleRoom battle)
            {
                battle.OnBattleRequested += StartBattle;
            }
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
        if (room is BattleRoom battle)
        {
            battle.OnBattleRequested -= StartBattle;
            if (battleView != null)
            {
                battleView.Close();
            }
        }
        CurrentRoom = null;
        CurrentStatus = RoomStatus.Ready;
        room.Exit();
    }

    private void OnDisable()
    {
        ExitRoom();
    }
}
