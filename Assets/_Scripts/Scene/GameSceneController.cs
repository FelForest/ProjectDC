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

        poolManager.Setup();

        playerManager.Setup();
        moduleManager.Setup();

        bulletObjectCreator.Setup();
        cartridgeCreator.Setup();

        mapManager.Setup();

        playerHUD.Setup(playerManager.Player);

        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
    }
}
