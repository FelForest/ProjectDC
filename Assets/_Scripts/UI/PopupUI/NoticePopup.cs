using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class NoticePopup : PopupUI
{
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button okButton;

    public static void Show(string message)
    {
        UIManager ui = UIManager.Instance;
        ui.OpenPopupAsync(Constants.UI.Popup.Notice, ui.destroyCancellationToken,
            popup => ((NoticePopup)popup).messageText.text = message).Forget();
    }

    protected override void Bind()
    {
        okButton.onClick.AddListener(Close);
    }

    protected override void Unbind()
    {
        okButton.onClick.RemoveListener(Close);
    }

    public override void OnOpened()
    {
        okButton.Select();
    }

    private void Close()
    {
        UIManager.Instance.ClosePopup(this);
    }
}
