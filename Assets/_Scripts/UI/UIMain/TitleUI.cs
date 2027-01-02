using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class TitleUI : UIMain
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadGameButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button quitButton;
    
    // 각각에게 필요한 것들 바인딩
    public override UniTask SetupAsync(CancellationToken token)
    {
        BindButtons();
        
        // 그 뭐냐 이어하기 활성화 여부를 여기에서 설정하면 되는거 같은데, 뭐 이거 불린다는거는 그 뭐냐 데이터 로딩은 끝난거니
        loadGameButton.interactable = GameManager.Instance.RunData != null;
        
        return UniTask.CompletedTask;
    }
    
    
    private void BindButtons()
    {
        UnbindButtons();

        newGameButton.onClick.AddListener(OnNewGameClicked);
        loadGameButton.onClick.AddListener(OnLoadGameClicked);
        settingButton.onClick.AddListener(OnSettingsClicked);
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

        if (settingButton != null)
        {
            settingButton.onClick.RemoveListener(OnSettingsClicked);
        }
    }

    private void OnNewGameClicked()
    {
        GameManager gm = GameManager.Instance;
        if (!gm.HasRunSave)
        {
            gm.StartNewGame();
            return;
        }

        UIManager.Instance.OpenPopupAsync(
            Constants.UI.Popup.Confirm,
            destroyCancellationToken,
            popup => ((ConfirmPopup)popup).SetConfirmAction(OnNewGameConfirmed)
        ).Forget();
    }

    private bool OnNewGameConfirmed()
    {
        GameManager gm = GameManager.Instance;
        if (!gm.TryDiscardRun())
        {
            return false;
        }

        loadGameButton.interactable = false;
        gm.StartNewGame();
        return true;
    }

    private void OnLoadGameClicked()
    {
        GameManager.Instance.ContinueGame();
    }

    private void OnSettingsClicked()
    {
        UIManager.Instance.OpenPopupAsync(
            Constants.UI.Popup.Setting, destroyCancellationToken).Forget();
    }

    private void OnDestroy()
    {
        UnbindButtons();
    }
}
