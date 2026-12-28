using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public sealed class TitleSceneController : SceneController
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadGameButton;

    public override UniTask SetupAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        BindButtons();

        loadGameButton.interactable =
            GameManager.Instance.RunData != null;

        return UniTask.CompletedTask;
    }

    public override void Enter()
    {
    }

    private void BindButtons()
    {
        UnbindButtons();

        newGameButton.onClick.AddListener(OnNewGameClicked);
        loadGameButton.onClick.AddListener(OnLoadGameClicked);
    }

    private void UnbindButtons()
    {
        if (newGameButton != null)
        {
            newGameButton.onClick.RemoveListener(OnNewGameClicked);
        }

        if (loadGameButton != null)
        {
            loadGameButton.onClick.RemoveListener(OnLoadGameClicked);
        }
    }

    private void OnNewGameClicked()
    {
        GameManager.Instance.StartNewGame();
    }

    private void OnLoadGameClicked()
    {
        GameManager.Instance.ContinueGame();
    }

    private void OnDestroy()
    {
        UnbindButtons();
    }
}
