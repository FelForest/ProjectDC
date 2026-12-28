using System;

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
}
