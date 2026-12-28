using System;
using System.Collections.Generic;
using Module;

public static class RunDataFactory
{
    public static RunSaveData CreateNewRun(
        PlayerData playerData,
        MapData mapData,
        Difficulty difficulty)
    {
        if (playerData == null)
        {
            throw new ArgumentNullException(nameof(playerData));
        }

        if (mapData == null)
        {
            throw new ArgumentNullException(nameof(mapData));
        }

        return new RunSaveData
        {
            RunId = Guid.NewGuid().ToString(),
            Revision = 0,
            SavePoint = SavePoint.Map,

            Seed = new Random().Next(),
            MapId = mapData.Id,
            Difficulty = difficulty,

            Player = CreatePlayerData(playerData)
        };
    }

    public static RunSaveData CreateSnapshot(
        RunSaveData current,
        Player player,
        IReadOnlyList<ModuleBase> modules,
        MapManager mapManager,
        SavePoint savePoint,
        IReadOnlyList<uint> rewardModuleIds = null,
        uint rewardBulletId = GameData.NoneId,
        int rewardBulletPrice = 0)
    {
        if (current == null)
        {
            throw new ArgumentNullException(nameof(current));
        }

        bool isReward = savePoint == SavePoint.Reward;

        bool hasBulletReward =
            rewardBulletId != GameData.NoneId &&
            rewardBulletPrice > 0;

        bool hasModuleReward =
            rewardModuleIds != null &&
            rewardModuleIds.Count > 0;

        if (isReward && !hasBulletReward && !hasModuleReward)
        {
            throw new InvalidOperationException(
                "보상 저장에 필요한 데이터가 없습니다.");
        }

        return new RunSaveData
        {
            SaveVersion = current.SaveVersion,
            RunId = current.RunId,
            Revision = current.Revision + 1,
            SavePoint = savePoint,

            Seed = current.Seed,
            MapId = current.MapId,
            Difficulty = current.Difficulty,
            CurrentRoomId = mapManager.CurrentRoomId,
            VisitedRooms = new List<int>(mapManager.VisitedRooms),

            Player = CreatePlayerData(player, modules),

            RewardBulletId = isReward && hasBulletReward
                ? rewardBulletId
                : GameData.NoneId,

            RewardBulletPrice = isReward && hasBulletReward
                ? rewardBulletPrice
                : 0,

            RewardModuleIds = isReward && hasModuleReward
                ? new List<uint>(rewardModuleIds)
                : new List<uint>()
        };
    }

    private static PlayerSaveData CreatePlayerData(PlayerData playerData)
    {
        if (playerData.CharacterData == null)
        {
            throw new InvalidOperationException(
                "플레이어의 CharacterData가 없습니다.");
        }

        if (playerData.BulletSet == null)
        {
            throw new InvalidOperationException(
                "플레이어의 BulletSet이 없습니다.");
        }

        HealthStat health =
            (HealthStat)playerData.CharacterData.Health.CreateStat();

        PlayerSaveData data = new PlayerSaveData
        {
            PlayerId = playerData.Id,
            CurrentHealth = health.CurrentHealth,
            Currency = 0
        };

        foreach (BulletData bulletData in playerData.BulletSet.Bullets)
        {
            data.Bullets.Add(CreateBulletData(bulletData));
        }

        return data;
    }

    private static PlayerSaveData CreatePlayerData(
        Player player,
        IReadOnlyList<ModuleBase> modules)
    {
        HealthStat health = player.Stat.GetStat<HealthStat>();

        PlayerSaveData data = new PlayerSaveData
        {
            PlayerId = player.Data.Id,
            CurrentHealth = health.CurrentHealth,
            Currency = player.Wallet.Currency
        };

        foreach (Bullet bullet in player.Pile.PlayerPile)
        {
            data.Bullets.Add(CreateBulletData(bullet));
        }

        foreach (ModuleBase module in modules)
        {
            data.InventoryModuleIds.Add(module.DataId);
        }

        return data;
    }

    private static BulletSaveData CreateBulletData(BulletData bulletData)
    {
        if (bulletData == null)
        {
            throw new ArgumentNullException(nameof(bulletData));
        }

        if (bulletData.Modules.Length > bulletData.ModuleSlotCount)
        {
            throw new InvalidOperationException(
                $"{bulletData.name}의 초기 모듈이 슬롯 수를 초과했습니다.");
        }

        uint[] moduleIds = new uint[bulletData.ModuleSlotCount];

        for (int i = 0; i < bulletData.Modules.Length; i++)
        {
            ModuleData module = bulletData.Modules[i];

            if (module != null)
            {
                moduleIds[i] = module.Id;
            }
        }

        return new BulletSaveData
        {
            BulletId = bulletData.Id,
            ModuleIds = moduleIds
        };
    }

    private static BulletSaveData CreateBulletData(Bullet bullet)
    {
        uint[] moduleIds = new uint[bullet.Modules.Count];

        for (int i = 0; i < bullet.Modules.Count; i++)
        {
            ModuleBase module = bullet.Modules[i];

            if (module != null)
            {
                moduleIds[i] = module.DataId;
            }
        }

        return new BulletSaveData
        {
            BulletId = bullet.DataId,
            ModuleIds = moduleIds
        };
    }
}
