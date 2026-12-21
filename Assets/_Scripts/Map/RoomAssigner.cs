using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public sealed class RoomAssigner
{
    private readonly MapData data;

    public RoomAssigner(MapData data)
    {
        this.data = data;
    }

    public MapLayout Assign(MapLayout layout)
    {
        var budgets = data.GetDifficultyBudget(layout.Difficulty);
        if (budgets.FloorBudgets.Count < layout.StageCount)
        {
            throw new InvalidOperationException($"{layout.Difficulty} 난이도의 층별 예산이 부족합니다.");
        }

        var previousRooms = GetPreviousRooms(layout.Connections);
        var assignedTypes = new Dictionary<int, RoomType>(layout.Rooms.Count);
        var rooms = new List<RoomInfo>(layout.Rooms.Count);

        // MapManager가 방 ID를 오름차순으로 정렬하므로 이전 층의 배정은 이미 끝나 있다.
        foreach (var info in layout.Rooms)
        {
            previousRooms.TryGetValue(info.Id, out var previous);
            var type = SelectRoomType(info, layout.StageCount, previous, assignedTypes);
            int budget = CalculateBudget(info.Floor, type, budgets);
            rooms.Add(new RoomInfo(info.Id, info.Seed, budget, type, info.InitialStatus));
            assignedTypes.Add(info.Id, type);
        }

        return new MapLayout(layout.Seed, layout.Difficulty, layout.GenerationAttempts,
            rooms, new List<MapConnection>(layout.Connections), layout.StageCount, layout.RoomCountPerFloor);
    }

    private static Dictionary<int, List<int>> GetPreviousRooms(IReadOnlyList<MapConnection> connections)
    {
        var result = new Dictionary<int, List<int>>();
        foreach (var connection in connections)
        {
            if (!result.TryGetValue(connection.ToId, out var previous))
            {
                previous = new List<int>();
                result.Add(connection.ToId, previous);
            }
            previous.Add(connection.FromId);
        }
        return result;
    }

    private RoomType SelectRoomType(RoomInfo info, int stageCount, List<int> previous,
        Dictionary<int, RoomType> assignedTypes)
    {
        if (info.Type == RoomType.Start || info.IsBoss)
        {
            return info.Type;
        }
        if (info.Floor == 1)
        {
            return RoomType.Battle;
        }
        if (info.Floor == stageCount)
        {
            return RoomType.Rest;
        }

        int elite = info.Floor >= data.EliteStartFloor ? data.EliteWeight : 0;
        // 마지막 일반 층이 정비방으로 고정되므로 그 직전 층에서는 정비방을 제외한다.
        int rest = info.Floor >= data.RestStartFloor && info.Floor < stageCount - 1
            ? data.RestWeight : 0;

        // 합류 지점은 어느 경로에서 진입해도 같은 특수방이 연속되지 않아야 한다.
        foreach (int id in previous)
        {
            if (assignedTypes[id] == RoomType.Elite)
            {
                elite = 0;
            }
            else if (assignedTypes[id] == RoomType.Rest)
            {
                rest = 0;
            }
        }

        return GetRandomRoomType(info.Seed, data.BattleWeight, elite, rest);
    }

    private static RoomType GetRandomRoomType(int seed, int battle, int elite, int rest)
    {
        int total = checked(battle + elite + rest);
        if (total <= 0)
        {
            return RoomType.Battle;
        }

        // 같은 방 시드를 쓰는 웨이브 선택과 난수열을 분리한다.
        var random = new Random(seed ^ 0x51A7BEEF);
        int value = random.Next(total);
        if (value < battle)
        {
            return RoomType.Battle;
        }
        return value < battle + elite ? RoomType.Elite : RoomType.Rest;
    }

    private int CalculateBudget(int floor, RoomType type, DifficultyBudget budgets)
    {
        switch (type)
        {
            case RoomType.Battle:
            {
                return budgets.FloorBudgets[floor - 1];
            }
            case RoomType.Elite:
            {
                return Mathf.RoundToInt(budgets.FloorBudgets[floor - 1] * data.EliteBudgetMultiplier);
            }
            case RoomType.Boss:
            {
                return budgets.BossBudget;
            }
            default:
            {
                return 0;
            }
        }
    }
}
