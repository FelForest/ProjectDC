using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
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

    private readonly Queue<RoomInfo> pendingRooms = new();
    private readonly Dictionary<int, RoomBase> preparedRooms = new();
    private CancellationTokenSource prepareCts;

    private RoomFactory factory;
    private RoomObject currentRoomObject;

    public RoomBase CurrentRoom { get; private set; }
    public RoomStatus CurrentStatus { get; private set; } = RoomStatus.Ready;
    public event Action<int> OnRoomCompleted;
    public event Action OnBattleDefeated;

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

    public void EnqueueRoom(RoomInfo info)
    {
        pendingRooms.Enqueue(info);

        if (prepareCts != null)
        {
            return;
        }

        prepareCts = new CancellationTokenSource();
        PrepareRoomsAsync(prepareCts).Forget();
    }

    private async UniTask PrepareRoomsAsync(CancellationTokenSource cts)
    {
        var token = cts.Token;

        try
        {
            while (pendingRooms.Count > 0)
            {
                await UniTask.NextFrame(token);
                token.ThrowIfCancellationRequested();

                var info = pendingRooms.Dequeue();
                if (preparedRooms.ContainsKey(info.Id))
                {
                    continue;
                }

                if (!factory.TryCreate(info, out var room))
                {
                    Debug.LogWarning($"방 선행 생성 실패. Id: {info.Id}, Type: {info.Type}");
                    continue;
                }

                preparedRooms.Add(info.Id, room);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // 방 선택 또는 맵 초기화로 인한 정상적인 취소
        }
        finally
        {
            // 취소 직후 시작한 새 작업의 토큰은 유지한다.
            if (prepareCts == cts)
            {
                prepareCts = null;
            }

            cts.Dispose();
        }
    }

    public void ClearPreparedRooms()
    {
        var cts = prepareCts;
        prepareCts = null;
        cts?.Cancel();

        pendingRooms.Clear();
        preparedRooms.Clear();
    }

    public bool TryEnterRoom(RoomInfo info)
    {
        if (CurrentRoom != null)
        {
            return false;
        }

        if (!preparedRooms.TryGetValue(info.Id, out var room))
        {
            if (!factory.TryCreate(info, out room))
            {
                Debug.LogWarning($"등록되지 않은 방입니다. Id: {info.Id}, Type: {info.Type}");
                return false;
            }
        }

        if (!TryEnterRoom(room))
        {
            return false;
        }

        ClearPreparedRooms();
        return true;
    }

    public bool TryRestoreBattleRoom(
        RoomInfo info,
        bool restoreReward = false)
    {
        if (CurrentRoom != null)
        {
            return false;
        }

        if (!factory.TryCreate(info, out var room))
        {
            return false;
        }

        if (room is not BattleRoom battleRoom)
        {
            return false;
        }

        if (!TryEnterRoom(battleRoom, restoreReward))
        {
            return false;
        }

        ClearPreparedRooms();
        return true;
    }

    private bool TryEnterRoom(
        RoomBase room,
        bool restoreReward = false)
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
        if (room is BattleRoom battleRoom)
        {
            battleRoom.OnDefeated += HandleBattleDefeated;
        }

        try
        {
            currentRoomObject.Setup(room);

            if (restoreReward)
            {
                battleView.RestoreReward();
            }
            else
            {
                room.Enter();
            }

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

        if (CurrentStatus != RoomStatus.Cleared)
        {
            ClearPreparedRooms();
        }

        var room = CurrentRoom;
        room.OnCompleted -= HandleRoomCompleted;
        if (room is BattleRoom battleRoom)
        {
            battleRoom.OnDefeated -= HandleBattleDefeated;
        }

        if (currentRoomObject != null)
        {
            currentRoomObject.Clear();
        }

        currentRoomObject = null;
        CurrentRoom = null;
        CurrentStatus = RoomStatus.Ready;
        room.Exit();
    }

    private void HandleBattleDefeated()
    {
        OnBattleDefeated?.Invoke();
    }

    private void OnDisable()
    {
        ExitRoom();
        ClearPreparedRooms();
    }
}
