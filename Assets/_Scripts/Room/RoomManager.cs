using System;
using System.Collections.Generic;
using UnityEngine;

// 현재 방의 입장, 진행 상태, 완료 및 퇴장을 관리한다.
// 각 방의 고유 로직과 완료 조건은 RoomBase의 파생 클래스에서 처리한다.
//
// TODO: 방 종류가 추가되면 RoomBase의 공통 생명주기 이벤트를 통해
// 방별 처리와 완료 후 처리, 다음 방 선택 등을 연결한다.
//
// TODO: RoomManager는 하나만 운용할 예정이지만,
// 현재는 전역 접근이 필요하지 않아 Singleton 적용을 보류한다.
// 추후 다른 시스템과의 의존 관계를 확인한 뒤 결정한다.
public class RoomManager : MonoBehaviour
{
    [SerializeField] private BattleRoomView battleView;
    [SerializeField] private bool enterBattleOnStart;
    [SerializeField] private int testSeed = 12345;
    [SerializeField, Min(0)] private int testBudget;
    [SerializeField] private List<WaveData> waves = new();
    private RoomFactory factory;

    private void Awake()
    {
        factory = new RoomFactory(new WaveGenerator(waves));
    }

    private void Start()
    {
        // 독립 전투 테스트 씬에서만 사용한다.
        if (enterBattleOnStart)
        {
            TryEnterRoom(new RoomInfo(0, testSeed, testBudget, RoomType.Battle));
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
