using System;
using System.Collections.Generic;
using UnityEngine;

public class MapManager : Singleton<MapManager>
{
    public const int FloorCount = 15;
    public const int RoomCountPerFloor = 7;
    public const int PathCount = 6;

    [Header("맵 생성 확인")]
    [SerializeField] private int previewSeed = 12345;
    [SerializeField] private Difficulty previewDifficulty = Difficulty.Normal;
    [SerializeField] private Vector2 previewSpacing = new Vector2(2f, 1.5f);

    public MapLayout CurrentMap { get; private set; }
    public event Action<MapLayout> OnMapGenerated;

    public void GenerateMap(int seed, Difficulty difficulty)
    {
        // 유효한 결과만 현재 맵으로 교체한다.
        CurrentMap = CreateMap(seed, difficulty);
        OnMapGenerated?.Invoke(CurrentMap);
    }

    public static MapLayout CreateMap(int seed, Difficulty difficulty)
    {
        // 전역 난수를 사용하지 않아 다른 시스템의 추첨 순서에 영향을 받지 않는다.
        var random = new System.Random(seed);
        var rooms = new Dictionary<int, RoomInfo>();
        var edges = new List<MapConnection>();
        var edgeKeys = new HashSet<int>();
        int firstStartPosition = -1;

        for (int path = 0; path < PathCount; path++)
        {
            int position;
            if (path == 1)
            {
                // 두 번째 경로는 첫 시작 위치를 건너뛰어 서로 다른 시작방을 보장한다.
                position = random.Next(RoomCountPerFloor - 1);
                if (position >= firstStartPosition)
                {
                    position++;
                }
            }
            else
            {
                position = random.Next(RoomCountPerFloor);
                if (path == 0)
                {
                    firstStartPosition = position;
                }
            }
            AddRoom(rooms, seed, 0, position);

            for (int floor = 0; floor < FloorCount - 1; floor++)
            {
                int fromId = GetRoomId(floor, position);
                var candidates = new List<int>(3);
                for (int nextPosition = position - 1; nextPosition <= position + 1; nextPosition++)
                {
                    if (nextPosition < 0 || nextPosition >= RoomCountPerFloor)
                    {
                        continue;
                    }
                    if (!CrossesExisting(rooms, edges, floor, position, nextPosition))
                    {
                        candidates.Add(nextPosition);
                    }
                }

                // 인접 위치로만 연결하므로 같은 위치로 직진하는 후보는 항상 남는다.
                int next = candidates[random.Next(candidates.Count)];
                AddRoom(rooms, seed, floor + 1, next);
                AddConnection(edges, edgeKeys, fromId, GetRoomId(floor + 1, next));
                position = next;
            }
        }

        int bossId = GetRoomId(FloorCount, RoomCountPerFloor / 2);
        rooms.Add(bossId, new RoomInfo(bossId, DeriveRoomSeed(seed, bossId), 0, RoomType.Boss));
        foreach (var room in rooms.Values)
        {
            if (room.Floor == FloorCount - 1)
            {
                AddConnection(edges, edgeKeys, room.Id, bossId);
            }
        }

        // 사전 순회 순서와 무관한 형태로 외부에 제공한다.
        var orderedRooms = new List<RoomInfo>(rooms.Values);
        orderedRooms.Sort((a, b) => a.Id.CompareTo(b.Id));
        edges.Sort((a, b) => a.FromId != b.FromId
            ? a.FromId.CompareTo(b.FromId) : a.ToId.CompareTo(b.ToId));
        var map = new MapLayout(seed, difficulty, 1, orderedRooms, edges);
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

    private static void AddConnection(List<MapConnection> edges, HashSet<int> keys, int fromId, int toId)
    {
        if (keys.Add(fromId * 1000 + toId))
        {
            edges.Add(new MapConnection(fromId, toId));
        }
    }

    private static bool CrossesExisting(Dictionary<int, RoomInfo> rooms, List<MapConnection> edges,
        int floor, int fromPosition, int toPosition)
    {
        foreach (var edge in edges)
        {
            var from = rooms[edge.FromId];
            if (from.Floor != floor)
            {
                continue;
            }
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
            if (room.RoomNumber < 0 || room.RoomNumber >= RoomCountPerFloor
                || room.Floor < 0 || room.Floor > FloorCount
                || room.Id != GetRoomId(room.Floor, room.RoomNumber)
                || room.IsBoss != (room.Floor == FloorCount))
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
        if (startCount < 2 || bossCount != 1)
        {
            error = "시작방은 2개 이상, 보스방은 1개여야 합니다.";
            return false;
        }

        var keys = new HashSet<int>();
        var checkedEdges = new List<MapConnection>();
        foreach (var edge in map.Connections)
        {
            if (edge == null || !rooms.ContainsKey(edge.FromId) || !rooms.ContainsKey(edge.ToId))
            {
                error = "존재하지 않는 방에 연결되어 있습니다.";
                return false;
            }
            var from = rooms[edge.FromId];
            var to = rooms[edge.ToId];
            if (to.Floor != from.Floor + 1
                || (!to.IsBoss && Math.Abs(to.RoomNumber - from.RoomNumber) > 1)
                || !keys.Add(edge.FromId * 1000 + edge.ToId))
            {
                error = "진행 방향, 인접 조건 또는 연결 중복 규칙에 어긋납니다.";
                return false;
            }
            if (!to.IsBoss && CrossesExisting(rooms, checkedEdges, from.Floor, from.RoomNumber, to.RoomNumber))
            {
                error = "X자로 교차하는 연결이 있습니다.";
                return false;
            }
            checkedEdges.Add(edge);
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
        Debug.Log($"맵 생성 완료: 시드 {CurrentMap.Seed}, 방 {CurrentMap.Rooms.Count}개, 연결 {CurrentMap.Connections.Count}개, 시도 {CurrentMap.GenerationAttempts}회", this);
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
                (room.RoomNumber - RoomCountPerFloor / 2) * previewSpacing.y, 0f);
            positions.Add(room.Id, position);
            Gizmos.color = room.IsBoss ? Color.red : room.Floor == 0 ? Color.green : Color.white;
            Gizmos.DrawSphere(position, room.IsBoss ? 0.25f : 0.15f);
        }
        Gizmos.color = Color.gray;
        foreach (var edge in CurrentMap.Connections)
        {
            Gizmos.DrawLine(positions[edge.FromId], positions[edge.ToId]);
        }
    }
}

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
    public IReadOnlyList<RoomInfo> Rooms { get; }
    public IReadOnlyList<MapConnection> Connections { get; }

    public MapLayout(int seed, Difficulty difficulty, int generationAttempts,
        List<RoomInfo> rooms, List<MapConnection> connections)
    {
        Seed = seed;
        Difficulty = difficulty;
        GenerationAttempts = generationAttempts;
        Rooms = new List<RoomInfo>(rooms).AsReadOnly();
        Connections = new List<MapConnection>(connections).AsReadOnly();
    }
}
