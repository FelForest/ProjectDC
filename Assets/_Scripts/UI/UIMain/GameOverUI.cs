using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameOverUI : MonoBehaviour
{
    [SerializeField] private Button titleButton;
    [SerializeField] private TMP_Text resultText;

    [SerializeField] private Button retryButton;
    [SerializeField] private TMP_Text deleteWarning;

    private void OnEnable()
    {
        UIManager ui = UIManager.Instance;
        if (ui != null)
        {
            ui.ActiveGameOverUI = this;
            ui.ClearPopup();
        }

        titleButton.onClick.AddListener(OnTitleClicked);
        retryButton.onClick.AddListener(OnRetryClicked);
    }

    private void OnDisable()
    {
        UIManager ui = UIManager.Instance;
        if (ui != null && ui.ActiveGameOverUI == this)
        {
            ui.ActiveGameOverUI = null;
        }

        titleButton.onClick.RemoveListener(OnTitleClicked);
        retryButton.onClick.RemoveListener(OnRetryClicked);
    }

    public void Show(bool deleted)
    {
        ShowResult("GAME OVER", deleted);
    }

    public void ShowClear(bool deleted)
    {
        ShowResult("GAME CLEAR", deleted);
    }

    private void ShowResult(string message, bool deleted)
    {
        if (resultText != null)
        {
            resultText.text = message;
        }
        else
        {
            Debug.LogError($"GameOverUI의 Result Text를 연결하세요. 결과: {message}", this);
        }

        retryButton.gameObject.SetActive(!deleted);
        deleteWarning.gameObject.SetActive(!deleted);
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        (deleted ? titleButton : retryButton).Select();
    }

    private void OnRetryClicked()
    {
        if (GameManager.Instance.TryEndRun())
        {
            GameManager.Instance.ReturnToTitle();
            return;
        }

        deleteWarning.text = "Retry failed. Check file access.\nReturning to title may restore this run after restart.";
    }

    private void OnTitleClicked()
    {
        GameManager.Instance.ReturnToTitle();
    }
}
