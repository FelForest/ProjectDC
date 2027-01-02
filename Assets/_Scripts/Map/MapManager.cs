using System;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : Singleton<MapManager>
{
    [Header("맵 생성 설정 (시작방과 보스방 제외)")]
    [SerializeField] private MapData mapData;
    [SerializeField, Min(1)] private int stageCount = 10;
    [SerializeField, Range(1, 10)] private int roomCountPerFloor = 7;
    [SerializeField, Min(1)] private int pathCount = 6;

    [Header("맵 생성 확인")]
    [SerializeField] private int previewSeed = 12345;
    [SerializeField] private Difficulty previewDifficulty = Difficulty.Normal;
    [SerializeField] private Vector2 previewSpacing = new Vector2(2f, 1.5f);

    [Header("방 진행 관리")]
    [SerializeField] private RoomManager roomManager;
    [SerializeField] private MapView mapView;
    [SerializeField] private GameObject mapRoot;

    private readonly List<int> visitedRooms = new();
    private int currentRoomId;

    public IReadOnlyList<int> VisitedRooms => visitedRooms;

    public int CurrentRoomId => currentRoomId;
    public MapLayout CurrentMap { get; private set; }
    public event Action<MapLayout> OnMapGenerated;
    public event Action OnBattleEntered;
    public event Action OnMapProgressUpdated;
    public event Action OnRunCleared;

    public void Setup(RunSaveData runData, GameDatabase database)
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }

        if (runData == null)
        {
            throw new ArgumentNullException(nameof(runData));
        }

        mapData = database.GetRequiredData<MapData>(runData.MapId);

        GenerateMap(runData.Seed, runData.Difficulty);
        var status = RunSaveValidator.ValidatePath(runData, CurrentMap);
        if (status != RunLoadStatus.Success)
        {
            throw new RunRestoreException(status);
        }
        RestoreProgress(runData);
    }

    private void OnEnable()
    {
        if (mapView != null && roomManager != null)
        {
            mapView.OnRoomSelected += HandleRoomSelected;
            roomManager.OnRoomCompleted += HandleRoomCompleted;
        }
    }

    private void OnDisable()
    {
        if (mapView != null)
        {
            mapView.OnRoomSelected -= HandleRoomSelected;
        }

        if (roomManager != null)
        {
            roomManager.OnRoomCompleted -= HandleRoomCompleted;
        }
    }

    public void GenerateMap(int seed, Difficulty difficulty)
    {
        if (mapData == null)
        {
            throw new InvalidOperationException("MapManager에 MapData가 연결되지 않았습니다.");
        }

        if (roomManager != null && roomManager.CurrentRoom != null)
        {
            throw new InvalidOperationException("방을 진행하는 동안에는 맵을 다시 생성할 수 없습니다.");
        }

        var layout = CreateMap(seed, difficulty, stageCount, roomCountPerFloor, pathCount);
        CurrentMap = new RoomAssigner(mapData).Assign(layout);
        if (roomManager != null)
        {
            roomManager.ClearPreparedRooms();
        }

        currentRoomId = CurrentMap.Rooms[0].Id;
        visitedRooms.Clear();

        OnMapGenerated?.Invoke(CurrentMap);
    }

    private void RestoreProgress(RunSaveData runData)
    {
        if (runData.VisitedRooms.Count == 0)
        {
            return;
        }

        foreach (int roomId in runData.VisitedRooms)
        {
            RecordVisit(roomId);
        }

        currentRoomId = visitedRooms[^1];

        if (runData.SavePoint == SavePoint.Map)
        {
            PrepareNextRooms(currentRoomId);
            RefreshMap();
        }
    }

    public void RestoreRoom(int roomId, bool restoreReward = false)
    {
        if (CurrentMap == null || roomManager == null || mapRoot == null)
        {
            throw new InvalidOperationException("방 복원에 필요한 맵 설정이 없습니다.");
        }

        if (!CurrentMap.TryGetRoomInfo(roomId, out var info))
        {
            throw new InvalidOperationException($"복원할 방이 없습니다. ID {roomId}");
        }

        if (!CanEnterRoom(roomId))
        {
            throw new InvalidOperationException(
                $"저장된 경로에서 입장할 수 없는 방입니다. ID {roomId}");
        }

        if (!roomManager.TryRestoreBattleRoom(info, restoreReward))
        {
            throw new InvalidOperationException($"전투방 복원에 실패했습니다. ID {roomId}");
        }

        currentRoomId = roomId;
        PrepareNextRooms(roomId);
        CloseMap();
    }

    private void RecordVisit(int roomId)
    {
        if (visitedRooms.Contains(roomId))
        {
            return;
        }

        visitedRooms.Add(roomId);
    }

    public bool CanEnterRoom(int roomId)
    {
        if (CurrentMap == null || roomManager == null || roomManager.CurrentRoom != null)
        {
            return false;
        }

        if (visitedRooms.Count == 0)
        {
            return roomId == CurrentMap.Rooms[0].Id;
        }

        if (visitedRooms.Contains(roomId))
        {
            return false;
        }

        return CurrentMap.IsConnected(currentRoomId, roomId);
    }

    private void RefreshMap()
    {
        if (CurrentMap == null || mapView == null)
        {
            return;
        }

        if (visitedRooms.Count == 0)
        {
            mapView.SetRoomSelectionState(CurrentMap.Rooms[0].Id, RoomSelectionState.Available);
            return;
        }

        mapView.ShowProgress(currentRoomId, visitedRooms);
    }

    private void PrepareNextRooms(int roomId)
    {
        var nextRooms = CurrentMap.GetNextRoomIds(roomId);

        for (int i = 0; i < nextRooms.Count; i++)
        {
            int nextId = nextRooms[i];

            if (CurrentMap.TryGetRoomInfo(nextId, out var info))
            {
                roomManager.EnqueueRoom(info);
            }
        }
    }

    private void HandleRoomSelected(int roomId)
    {
        if (!CanEnterRoom(roomId))
        {
            RefreshMap();
            return;
        }

        if (!CurrentMap.TryGetRoomInfo(roomId, out var info))
        {
            Debug.LogError($"방 정보를 찾을 수 없습니다. Id: {roomId}");
            RefreshMap();
            return;
        }

        // 시작방은 실제 입장 없이 다음 방을 활성화한다.
        if (info.Type == RoomType.Start)
        {
            RecordVisit(roomId);
            roomManager.ClearPreparedRooms();
            PrepareNextRooms(roomId);
            RefreshMap();
            return;
        }

        if (mapRoot == null)
        {
            Debug.LogError("MapRoot가 연결되지 않았습니다.");
            RefreshMap();
            return;
        }

        try
        {
            EnterSelectedRoom(info);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            roomManager.ExitRoom();
            GameManager.Instance.RecoverToTitle(RunLoadStatus.BattleFailed);
        }
    }

    private void EnterSelectedRoom(RoomInfo info)
    {
        int roomId = info.Id;
        if (!roomManager.TryEnterRoom(info))
        {
            RefreshMap();
            return;
        }

        PrepareNextRooms(roomId);

        // 입장 도중 즉시 완료된 방은 맵을 다시 닫지 않는다.
        if (roomManager.CurrentRoom != null)
        {
            currentRoomId = roomId;
            CloseMap();

            if (roomManager.CurrentRoom is BattleRoom)
            {
                OnBattleEntered?.Invoke();
            }
        }
    }

    private void HandleRoomCompleted(int roomId)
    {
        if (CurrentMap == null || !CurrentMap.TryGetRoomInfo(roomId, out var info))
        {
            return;
        }

        currentRoomId = roomId;

        RecordVisit(roomId);
        roomManager.ExitRoom();

        if (info.IsBoss)
        {
            CloseMap();
            OnRunCleared?.Invoke();
            return;
        }

        OpenMap();
        RefreshMap();

        OnMapProgressUpdated?.Invoke();
    }

    private void OpenMap()
    {
        mapRoot.SetActive(true);
    }

    private void CloseMap()
    {
        mapRoot.SetActive(false);
    }

    public static MapLayout CreateMap(int seed, Difficulty difficulty,
        int stageCount = 10, int roomCountPerFloor = 7, int pathCount = 6)
    {
        if (stageCount < 1 || stageCount > int.MaxValue / 10 - 1)
        {
            throw new ArgumentOutOfRangeException(nameof(stageCount));
        }
        if (roomCountPerFloor < 1 || roomCountPerFloor > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(roomCountPerFloor));
        }
        if (pathCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pathCount));
        }

        // 전역 난수를 사용하지 않아 다른 시스템의 추첨 순서에 영향을 받지 않는다.
        var random = new System.Random(seed);
        var rooms = new Dictionary<int, RoomInfo>();
        var edges = new List<MapConnection>();
        var edgeKeys = new HashSet<(int, int)>();
        var edgesByFloor = CreateFloorLists(stageCount);
        int startId = GetRoomId(0, roomCountPerFloor / 2);
        rooms.Add(startId, new RoomInfo(startId, DeriveRoomSeed(seed, startId), 0, RoomType.Start));
        int firstStartPosition = -1;

        for (int path = 0; path < pathCount; path++)
        {
            int position;
            if (path == 1 && roomCountPerFloor > 1)
            {
                // 두 경로 이상이면 첫 스테이지에서 서로 다른 선택지를 보장한다.
                position = random.Next(roomCountPerFloor - 1);
                if (position >= firstStartPosition)
                {
                    position++;
                }
            }
            else
            {
                position = random.Next(roomCountPerFloor);
                if (path == 0)
                {
                    firstStartPosition = position;
                }
            }
            AddRoom(rooms, seed, 1, position);
            AddConnection(edges, edgeKeys, startId, GetRoomId(1, position));

            for (int floor = 1; floor < stageCount; floor++)
            {
                int fromId = GetRoomId(floor, position);
                var floorEdges = edgesByFloor[floor];
                var candidates = new List<int>(3);
                for (int nextPosition = position - 1; nextPosition <= position + 1; nextPosition++)
                {
                    if (nextPosition < 0 || nextPosition >= roomCountPerFloor)
                    {
                        continue;
                    }
                    if (!CrossesExisting(rooms, floorEdges, position, nextPosition))
                    {
                        candidates.Add(nextPosition);
                    }
                }

                // 인접 위치로만 연결하므로 같은 위치로 직진하는 후보는 항상 남는다.
                int next = candidates[random.Next(candidates.Count)];
                AddRoom(rooms, seed, floor + 1, next);
                AddConnection(edges, edgeKeys, fromId, GetRoomId(floor + 1, next), floorEdges);
                position = next;
            }
        }

        int bossId = GetRoomId(stageCount + 1, roomCountPerFloor / 2);
        rooms.Add(bossId, new RoomInfo(bossId, DeriveRoomSeed(seed, bossId), 0, RoomType.Boss));
        foreach (var room in rooms.Values)
        {
            if (room.Floor == stageCount)
            {
                AddConnection(edges, edgeKeys, room.Id, bossId);
            }
        }

        // 사전 순회 순서와 무관한 형태로 외부에 제공한다.
        var orderedRooms = new List<RoomInfo>(rooms.Values);
        orderedRooms.Sort((a, b) => a.Id.CompareTo(b.Id));
        edges.Sort((a, b) => a.FromId != b.FromId
            ? a.FromId.CompareTo(b.FromId) : a.ToId.CompareTo(b.ToId));
        var map = new MapLayout(seed, difficulty, 1, orderedRooms, edges, stageCount, roomCountPerFloor);
        if (!ValidateMap(map, out string error))
        {
            throw new InvalidOperationException($"맵 생성 규칙 오류: {error}");
        }
        return map;
    }

    private static int GetRoomId(int floor, int position)
    {
        // RoomInfo의 Floor = Id / 10, RoomNumber = Id % 10 규칙과 맞춘다.
        return floor * 10 + position;
    }

    private static int DeriveRoomSeed(int mapSeed, int nodeId)
    {
        // 방 시드를 구할 때 맵 생성용 난수를 소비하지 않는다.
        unchecked
        {
            uint value = (uint)mapSeed ^ ((uint)nodeId + 1u) * 0x9E3779B9u;
            value = (value ^ (value >> 16)) * 0x85EBCA6Bu;
            value = (value ^ (value >> 13)) * 0xC2B2AE35u;
            return (int)(value ^ (value >> 16));
        }
    }

    private static void AddRoom(Dictionary<int, RoomInfo> rooms, int seed, int floor, int position)
    {
        int id = GetRoomId(floor, position);
        if (!rooms.ContainsKey(id))
        {
            rooms.Add(id, new RoomInfo(id, DeriveRoomSeed(seed, id), 0, RoomType.Unassigned));
        }
    }

    // 인접한 두 층 사이의 선만 서로 교차할 수 있다.
    // 시작방과 보스방의 선은 한 점을 공유하므로 중간 층만 저장한다.
    private static List<MapConnection>[] CreateFloorLists(int stageCount)
    {
        var lists = new List<MapConnection>[stageCount];
        for (int floor = 1; floor < stageCount; floor++)
        {
            lists[floor] = new List<MapConnection>();
        }
        return lists;
    }

    private static void AddConnection(List<MapConnection> edges, HashSet<(int, int)> keys,
        int fromId, int toId, List<MapConnection> floorEdges = null)
    {
        if (keys.Add((fromId, toId)))
        {
            var edge = new MapConnection(fromId, toId);
            edges.Add(edge);
            floorEdges?.Add(edge);
        }
    }

    private static bool CrossesExisting(Dictionary<int, RoomInfo> rooms,
        List<MapConnection> floorEdges, int fromPosition, int toPosition)
    {
        foreach (var edge in floorEdges)
        {
            var from = rooms[edge.FromId];
            var to = rooms[edge.ToId];
            // 양 끝의 위아래 순서가 뒤집히면 교차한다. 같은 선, 분기, 합류는 허용한다.
            if ((fromPosition - from.RoomNumber) * (toPosition - to.RoomNumber) < 0)
            {
                return true;
            }
        }
        return false;
    }

    public static bool ValidateMap(MapLayout map, out string error)
    {
        error = null;
        if (map == null)
        {
            error = "맵이 없습니다.";
            return false;
        }

        var rooms = new Dictionary<int, RoomInfo>();
        var incoming = new Dictionary<int, int>();
        var outgoing = new Dictionary<int, int>();
        int startCount = 0;
        int bossCount = 0;
        foreach (var room in map.Rooms)
        {
            if (rooms.ContainsKey(room.Id))
            {
                error = "방이 없거나 ID가 중복되었습니다.";
                return false;
            }
            if (room.RoomNumber < 0 || room.RoomNumber >= map.RoomCountPerFloor
                || room.Floor < 0 || room.Floor > map.BossFloor
                || room.Id != GetRoomId(room.Floor, room.RoomNumber)
                || (room.Type == RoomType.Start) != (room.Floor == 0)
                || room.IsBoss != (room.Floor == map.BossFloor)
                || ((room.Floor == 0 || room.IsBoss) && room.RoomNumber != map.RoomCountPerFloor / 2))
            {
                error = $"방 {room.Id}의 좌표 또는 보스 구분이 잘못되었습니다.";
                return false;
            }
            rooms.Add(room.Id, room);
            incoming.Add(room.Id, 0);
            outgoing.Add(room.Id, 0);
            if (room.Floor == 0)
            {
                startCount++;
            }
            if (room.IsBoss)
            {
                bossCount++;
            }
        }
        if (startCount != 1 || bossCount != 1)
        {
            error = "시작방과 보스방은 각각 1개여야 합니다.";
            return false;
        }

        var keys = new HashSet<(int, int)>();
        if (map.StageCount < 1 || map.StageCount > rooms.Count - 2)
        {
            error = "모든 층에 방이 하나 이상 필요합니다.";
            return false;
        }
        foreach (var edge in map.EnumerateConnections())
        {
            if (!rooms.TryGetValue(edge.FromId, out var from)
                || !rooms.TryGetValue(edge.ToId, out var to))
            {
                error = "존재하지 않는 방에 연결되어 있습니다.";
                return false;
            }
            if (to.Floor != from.Floor + 1
                || (from.Floor != 0 && !to.IsBoss && Math.Abs(to.RoomNumber - from.RoomNumber) > 1)
                || !keys.Add((edge.FromId, edge.ToId)))
            {
                error = "진행 방향, 인접 조건 또는 연결 중복 규칙에 어긋납니다.";
                return false;
            }
            if (from.Floor > 0 && !to.IsBoss)
            {
                // 일반 층은 한 칸까지만 이동하므로 양 끝의 열을 바꾼 대각선만 교차한다.
                int direction = to.RoomNumber - from.RoomNumber;
                if (direction != 0 && keys.Contains((from.Id + direction, to.Id - direction)))
                {
                    error = "X자로 교차하는 연결이 있습니다.";
                    return false;
                }
            }
            outgoing[from.Id]++;
            incoming[to.Id]++;
        }

        foreach (var room in rooms.Values)
        {
            if ((room.Floor > 0 && incoming[room.Id] == 0)
                || (!room.IsBoss && outgoing[room.Id] == 0))
            {
                error = $"방 {room.Id}에 입구 또는 출구가 없습니다.";
                return false;
            }
        }
        // 다음 층 연결만 허용하므로 입출구가 모두 있으면 시작점부터 보스까지 도달 가능하다.
        return true;
    }

    [ContextMenu("시드로 맵 생성")]
    private void GeneratePreview()
    {
        GenerateMap(previewSeed, previewDifficulty);
        Debug.Log($"맵 생성 완료: 시드 {CurrentMap.Seed}, 방 {CurrentMap.Rooms.Count}개, 연결 {CurrentMap.ConnectionCount}개, 시도 {CurrentMap.GenerationAttempts}회", this);
    }

    private void OnDrawGizmosSelected()
    {
        if (CurrentMap == null)
        {
            return;
        }
        var positions = new Dictionary<int, Vector3>();
        foreach (var room in CurrentMap.Rooms)
        {
            Vector3 position = transform.position + new Vector3(room.Floor * previewSpacing.x,
                CurrentMap.GetRowOffset(room.Id) * previewSpacing.y, 0f);
            positions.Add(room.Id, position);
            Gizmos.color = room.IsBoss ? Color.red : room.Floor == 0 ? Color.green : Color.white;
            Gizmos.DrawSphere(position, room.IsBoss ? 0.25f : 0.15f);
        }
        Gizmos.color = Color.gray;
        foreach (var edge in CurrentMap.EnumerateConnections())
        {
            Gizmos.DrawLine(positions[edge.FromId], positions[edge.ToId]);
        }
    }
}

// 이거 그래프해서 탐색하는것으로 해라

public sealed class MapConnection
{
    public int FromId { get; }
    public int ToId { get; }

    public MapConnection(int fromId, int toId)
    {
        FromId = fromId;
        ToId = toId;
    }
}

public sealed class MapLayout
{
    public int Seed { get; }
    public Difficulty Difficulty { get; }
    public int GenerationAttempts { get; }
    public int StageCount { get; }
    public int BossFloor => StageCount + 1;
    public int RoomCountPerFloor { get; }
    public IReadOnlyList<RoomInfo> Rooms { get; }
    public int ConnectionCount { get; }

    private readonly Dictionary<int, RoomInfo> roomsById;
    private readonly Dictionary<int, List<int>> adjacencyList;

    public MapLayout(int seed, Difficulty difficulty, int generationAttempts,
        List<RoomInfo> rooms, List<MapConnection> connections, int stageCount, int roomCountPerFloor)
    {
        StageCount = stageCount;
        RoomCountPerFloor = roomCountPerFloor;
        Seed = seed;
        Difficulty = difficulty;
        GenerationAttempts = generationAttempts;
        Rooms = new List<RoomInfo>(rooms).AsReadOnly();

        roomsById = new Dictionary<int, RoomInfo>(rooms.Count);
        adjacencyList = new Dictionary<int, List<int>>(rooms.Count);

        BuildRoomIndex();
        BuildAdjacencyList(connections);
        ConnectionCount = connections.Count;
    }

    internal MapLayout(MapLayout source, List<RoomInfo> rooms)
    {
        Seed = source.Seed;
        Difficulty = source.Difficulty;
        GenerationAttempts = source.GenerationAttempts;
        StageCount = source.StageCount;
        RoomCountPerFloor = source.RoomCountPerFloor;
        ConnectionCount = source.ConnectionCount;

        Rooms = new List<RoomInfo>(rooms).AsReadOnly();
        roomsById = new Dictionary<int, RoomInfo>(rooms.Count);
        BuildRoomIndex();

        // 방 타입과 예산을 배정해도 연결 관계는 그대로 유지된다.
        adjacencyList = source.adjacencyList;
    }

    private void BuildRoomIndex()
    {
        foreach (var room in Rooms)
        {
            roomsById.TryAdd(room.Id, room);
        }
    }

    private void BuildAdjacencyList(IReadOnlyList<MapConnection> connections)
    {
        foreach (var edge in connections)
        {
            if (edge == null)
            {
                throw new ArgumentException("연결 정보가 비어 있습니다.", nameof(connections));
            }

            if (!adjacencyList.TryGetValue(edge.FromId, out var nextRooms))
            {
                nextRooms = new List<int>();
                adjacencyList.Add(edge.FromId, nextRooms);
            }

            nextRooms.Add(edge.ToId);
        }
    }

    public IEnumerable<(int FromId, int ToId)> EnumerateConnections()
    {
        foreach (var pair in adjacencyList)
        {
            var nextRooms = pair.Value;
            for (int i = 0; i < nextRooms.Count; i++)
            {
                yield return (pair.Key, nextRooms[i]);
            }
        }
    }

    public bool TryGetRoomInfo(int roomId, out RoomInfo info)
    {
        return roomsById.TryGetValue(roomId, out info);
    }

    public IReadOnlyList<int> GetNextRoomIds(int roomId)
    {
        if (adjacencyList.TryGetValue(roomId, out var nextRooms))
        {
            return nextRooms;
        }

        return Array.Empty<int>();
    }

    public bool IsConnected(int fromId, int toId)
    {
        return adjacencyList.TryGetValue(fromId, out var nextRooms)
            && nextRooms.Contains(toId);
    }

    public float GetRowOffset(int roomId)
    {
        // 짝수 칸에서도 시작방과 보스방은 중앙에 놓는다.
        int floor = roomId / 10;
        return floor == 0 || floor == BossFloor ? 0f : roomId % 10 - (RoomCountPerFloor - 1) * 0.5f;
    }
}
