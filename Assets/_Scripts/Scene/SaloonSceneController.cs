using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public sealed class SaloonSceneController : SceneController
{
    [Header("UI")]
    [SerializeField] private PlayerSelectionView playerSelectionView;
    [SerializeField] private Button startButton;

    [Header("Run Settings")]
    [SerializeField] private MapData mapData;
    [SerializeField] private Difficulty difficulty = Difficulty.Normal;

    public override UniTask SetupAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        startButton.onClick.RemoveListener(OnStartClicked);
        startButton.onClick.AddListener(OnStartClicked);

        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
    }

    private void OnStartClicked()
    {
        PlayerData playerData = playerSelectionView.SelectedPlayer;

        if (playerData == null)
        {
            return;
        }

        RunSaveData data = RunDataFactory.CreateNewRun(
            playerData,
            mapData,
            difficulty);

        GameManager.Instance.StartRun(data);
    }

    private void OnDestroy()
    {
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(OnStartClicked);
        }
    }
}
