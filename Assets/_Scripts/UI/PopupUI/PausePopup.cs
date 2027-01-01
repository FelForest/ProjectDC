using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class PausePopup : PopupUI
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button saveExitButton;

    public override void OnOpened()
    {
        GameManager.Instance.Pause();
    }

    public override void OnClosed()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Resume();
        }
    }

    protected override void Bind()
    {
        continueButton.onClick.AddListener(ClosePausePopup);
        settingButton.onClick.AddListener(ShowSettingPopup);
        saveExitButton.onClick.AddListener(SaveExit);
    }

    protected override void Unbind()
    {
        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(ClosePausePopup);
        }

        if (settingButton != null)
        {
            settingButton.onClick.RemoveListener(ShowSettingPopup);
        }

        if (saveExitButton != null)
        {
            saveExitButton.onClick.RemoveListener(SaveExit);
        }
    }

    private void ShowSettingPopup()
    {
        UIManager.Instance.OpenPopupAsync(
            Constants.UI.Popup.Setting, destroyCancellationToken).Forget();
    }

    private void ClosePausePopup()
    {
        UIManager.Instance.ClosePopup(this);
    }

    private void SaveExit()
    {
        GameManager.Instance.SaveAndExit();
    }
}
