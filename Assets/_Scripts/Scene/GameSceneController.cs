using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public sealed class GameSceneController : SceneController
{
    [Header("Managers")]
    [SerializeField] private PoolManager poolManager;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private ModuleManager moduleManager;
    [SerializeField] private MapManager mapManager;

    [Header("Creators")]
    [SerializeField] private BulletObjectCreator bulletObjectCreator;
    [SerializeField] private CartridgeCreator cartridgeCreator;

    [Header("UI")]
    [SerializeField] private PlayerHUD playerHUD;

    [Header("Reward")]
    [SerializeField] private RewardManager rewardManager;
    [SerializeField] private RewardSystem rewardSystem;

    public override UniTask SetupAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        GameManager gm = GameManager.Instance;

        if (gm == null || gm.RunData == null)
        {
            throw new System.InvalidOperationException(
                "게임을 초기화할 모험 데이터가 없습니다.");
        }

        RunSaveData runData = gm.RunData;
        GameDatabase database = gm.Database;

        poolManager.Setup();

        playerManager.Setup(runData.Player, database);

        moduleManager.Setup(
            runData.Player.InventoryModuleIds,
            database);

        bulletObjectCreator.Setup();
        cartridgeCreator.Setup();

        mapManager.Setup(runData, database);

        playerHUD.Setup(playerManager.Player);

        if (rewardManager != null)
        {
            rewardManager.Setup();
        }

        if (rewardSystem != null)
        {
            rewardSystem.Setup();
        }

        BindSaveEvents();

        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
        GameManager gm = GameManager.Instance;
        RunSaveData data = gm.RunData;

        switch (data.SavePoint)
        {
            case SavePoint.Map:
            {
                break;
            }
            case SavePoint.Battle:
            {
                mapManager.RestoreRoom(data.CurrentRoomId);
                break;
            }
            case SavePoint.Reward:
            {
                RestoreReward(data, gm.Database);
                break;
            }
            default:
            {
                throw new InvalidOperationException(
                    $"지원하지 않는 저장 위치입니다. {data.SavePoint}");
            }
        }
    }

    private void RestoreReward(
        RunSaveData data,
        GameDatabase database)
    {
        if (rewardSystem == null ||
            rewardSystem != RewardSystem.Instance)
        {
            throw new InvalidOperationException(
                "RewardSystem 초기화 상태를 확인해야 합니다.");
        }

        if (data.RewardBulletId == GameData.NoneId ||
            data.RewardBulletPrice <= 0)
        {
            throw new InvalidOperationException(
                "저장된 총알 상품 정보가 올바르지 않습니다.");
        }

        BulletData bulletData =
            database.GetRequiredData<BulletData>(data.RewardBulletId);

        mapManager.RestoreRoom(
            data.CurrentRoomId,
            restoreReward: true);

        rewardSystem.SetBulletReward(
            bulletData,
            data.RewardBulletPrice);
    }

    private void BindSaveEvents()
    {
        UnbindSaveEvents();

        mapManager.OnBattleEntered += SaveBattleProgress;
        mapManager.OnMapProgressUpdated += SaveMapProgress;

        if (rewardSystem != null)
        {
            rewardSystem.OnRewardPresented += SaveRewardProgress;
            rewardSystem.OnBulletRewardPresented += SaveBulletRewardProgress;
        }
    }

    private void UnbindSaveEvents()
    {
        if (mapManager != null)
        {
            mapManager.OnBattleEntered -= SaveBattleProgress;
            mapManager.OnMapProgressUpdated -= SaveMapProgress;
        }

        if (rewardSystem != null)
        {
            rewardSystem.OnRewardPresented -= SaveRewardProgress;
            rewardSystem.OnBulletRewardPresented -= SaveBulletRewardProgress;
        }
    }

    private void SaveBattleProgress()
    {
        SaveRun(SavePoint.Battle);
    }

    private void SaveRewardProgress(IReadOnlyList<uint> rewardIds)
    {
        SaveRun(SavePoint.Reward, rewardIds);
    }

    private void SaveBulletRewardProgress(uint bulletId, int price)
    {
        SaveRun(
            SavePoint.Reward,
            rewardBulletId: bulletId,
            rewardBulletPrice: price);
    }

    private void SaveMapProgress()
    {
        SaveRun(SavePoint.Map);
    }

    private void SaveRun(
        SavePoint savePoint,
        IReadOnlyList<uint> rewardIds = null,
        uint rewardBulletId = GameData.NoneId,
        int rewardBulletPrice = 0)
    {
        GameManager gm = GameManager.Instance;

        RunSaveData snapshot = RunDataFactory.CreateSnapshot(
            gm.RunData,
            playerManager.Player,
            moduleManager.Modules,
            mapManager,
            savePoint,
            rewardIds,
            rewardBulletId,
            rewardBulletPrice);

        if (!gm.SaveRun(snapshot))
        {
            Debug.LogError(
                $"모험 진행 상태 저장에 실패했습니다. {savePoint}");
        }
    }

    private void OnDestroy()
    {
        UnbindSaveEvents();
    }
}
