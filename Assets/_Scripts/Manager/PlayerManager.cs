using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerManager : Singleton<PlayerManager>
{
    [field: SerializeField] public PlayerObject PlayerObject { get; private set; }

    public Player Player { get; private set; }

    public void Setup(PlayerSaveData saveData, GameDatabase database)
    {
        base.Setup();

        if (Instance != this || Player != null)
        {
            return;
        }

        if (saveData == null)
        {
            throw new ArgumentNullException(nameof(saveData));
        }

        PlayerData data =
            database.GetRequiredData<PlayerData>(saveData.PlayerId);

        Player player = new Player(
            data,
            saveData.CurrentHealth,
            saveData.Currency);

        foreach (BulletSaveData bulletData in saveData.Bullets)
        {
            player.Pile.AddBullet(
                CreateBullet(bulletData, database));
        }

        Player = player;
        PlayerObject.Setup(Player);
    }

    private Bullet CreateBullet(
        BulletSaveData saveData,
        GameDatabase database)
    {
        if (saveData == null || saveData.ModuleIds == null)
        {
            throw new InvalidOperationException(
                "저장된 총알 데이터가 올바르지 않습니다.");
        }

        BulletData data =
            database.GetRequiredData<BulletData>(saveData.BulletId);

        if (saveData.ModuleIds.Length != data.ModuleSlotCount)
        {
            throw new InvalidOperationException(
                $"{data.name}의 모듈 슬롯 수가 일치하지 않습니다.");
        }

        ModuleData[] modules = new ModuleData[saveData.ModuleIds.Length];

        for (int i = 0; i < modules.Length; i++)
        {
            uint id = saveData.ModuleIds[i];

            if (id == GameData.NoneId)
            {
                continue;
            }

            modules[i] = database.GetRequiredData<ModuleData>(id);
        }

        return new Bullet(data, modules);
    }

    public event Action<PlayerObject> OnPlayerDead;

    private void OnEnable()
    {
        if (PlayerObject != null)
        {
            PlayerObject.OnDeath += HandlePlayerDeath;
        }
    }

    private void OnDisable()
    {
        if (PlayerObject != null)
        {
            PlayerObject.OnDeath -= HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath(PlayerObject player)
    {
        OnPlayerDead?.Invoke(player);
    }
}
