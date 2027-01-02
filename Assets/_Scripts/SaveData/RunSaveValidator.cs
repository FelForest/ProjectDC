using System;

public static class RunSaveValidator
{
    public static RunLoadStatus Validate(RunSaveData data, GameDatabase database)
    {
        if (data == null)
        {
            return RunLoadStatus.InvalidData;
        }

        if (data.SaveVersion != Constants.Save.Version)
        {
            return RunLoadStatus.VersionMismatch;
        }

        PlayerSaveData player = data.Player;
        if (string.IsNullOrWhiteSpace(data.RunId) || data.Revision < 0 ||
            !Enum.IsDefined(typeof(SavePoint), data.SavePoint) ||
            !Enum.IsDefined(typeof(Difficulty), data.Difficulty) ||
            data.VisitedRooms == null || data.RewardModuleIds == null ||
            player == null || player.CurrentHealth <= 0 || player.Currency < 0 ||
            player.Bullets == null || player.InventoryModuleIds == null)
        {
            return RunLoadStatus.InvalidData;
        }

        if (database.GetData<MapData>(data.MapId) == null ||
            database.GetData<PlayerData>(player.PlayerId) == null)
        {
            return RunLoadStatus.MissingGameData;
        }

        foreach (BulletSaveData bullet in player.Bullets)
        {
            if (bullet == null || bullet.ModuleIds == null)
            {
                return RunLoadStatus.InvalidData;
            }

            BulletData definition = database.GetData<BulletData>(bullet.BulletId);
            if (definition == null)
            {
                return RunLoadStatus.MissingGameData;
            }

            if (bullet.ModuleIds.Length != definition.ModuleSlotCount)
            {
                return RunLoadStatus.ModuleSlotMismatch;
            }

            foreach (uint id in bullet.ModuleIds)
            {
                if (id != GameData.NoneId && database.GetData<ModuleData>(id) == null)
                {
                    return RunLoadStatus.MissingGameData;
                }
            }
        }

        foreach (uint id in player.InventoryModuleIds)
        {
            if (database.GetData<ModuleData>(id) == null)
            {
                return RunLoadStatus.MissingGameData;
            }
        }

        // 현재 복원 경로는 가격이 지정된 총알 보상만 지원한다.
        if (data.RewardModuleIds.Count != 0)
        {
            return RunLoadStatus.UnsupportedReward;
        }

        if (data.SavePoint == SavePoint.Reward)
        {
            if (data.RewardBulletId == GameData.NoneId || data.RewardBulletPrice <= 0)
            {
                return RunLoadStatus.InvalidData;
            }

            if (database.GetData<BulletData>(data.RewardBulletId) == null)
            {
                return RunLoadStatus.MissingGameData;
            }
        }
        else if (data.RewardBulletId != GameData.NoneId || data.RewardBulletPrice != 0)
        {
            return RunLoadStatus.InvalidData;
        }

        return RunLoadStatus.Success;
    }

    public static RunLoadStatus ValidatePath(RunSaveData data, MapLayout map)
    {
        var path = data.VisitedRooms;
        if (path.Count == 0)
        {
            return data.SavePoint == SavePoint.Map && data.Revision == 0 && data.CurrentRoomId == 0
                ? RunLoadStatus.Success : RunLoadStatus.InvalidMapProgress;
        }

        for (int i = 0; i < path.Count; i++)
        {
            if (!map.TryGetRoomInfo(path[i], out var room))
            {
                return RunLoadStatus.UnknownRoom;
            }

            if (room.IsBoss || (i == 0 ? path[i] != map.Rooms[0].Id
                : !map.IsConnected(path[i - 1], path[i])))
            {
                return RunLoadStatus.InvalidMapProgress;
            }
        }

        if (!map.TryGetRoomInfo(data.CurrentRoomId, out var current))
        {
            return RunLoadStatus.UnknownRoom;
        }

        if (data.SavePoint == SavePoint.Map)
        {
            return current.Id == path[^1] ? RunLoadStatus.Success : RunLoadStatus.InvalidMapProgress;
        }

        bool battle = current.Type == RoomType.Battle || current.Type == RoomType.Elite || current.IsBoss;
        return battle && map.IsConnected(path[^1], current.Id)
            ? RunLoadStatus.Success : RunLoadStatus.InvalidMapProgress;
    }
}
