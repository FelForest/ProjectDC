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

        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
    }
}
