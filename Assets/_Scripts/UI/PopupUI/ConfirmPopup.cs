using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ConfirmPopup : PopupUI
{
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    [SerializeField] private TMP_Text messageText;

    private Func<bool> onConfirm;

    public void SetConfirmAction(Func<bool> action)
    {
        onConfirm = action;
    }

    protected override void Bind()
    {
        confirmButton.onClick.AddListener(Confirm);
        cancelButton.onClick.AddListener(Cancel);
    }

    protected override void Unbind()
    {
        confirmButton.onClick.RemoveListener(Confirm);
        cancelButton.onClick.RemoveListener(Cancel);
    }

    public override void OnOpened()
    {
        cancelButton.Select();
    }

    public override void OnClosed()
    {
        onConfirm = null;
    }

    private void Confirm()
    {
        if (onConfirm == null)
        {
            return;
        }

        if (!onConfirm())
        {
            messageText.text = "Could not delete the save.\nCheck file access and try New Game again, or cancel.";
            cancelButton.Select();
            return;
        }

        onConfirm = null;
        UIManager.Instance.ClosePopup(this);
    }

    private void Cancel()
    {
        UIManager.Instance.ClosePopup(this);
    }
}
