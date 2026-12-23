using System;
using UnityEngine;

public sealed class UIManager : Singleton<UIManager>
{
    [Header("Player UI")]
    [SerializeField] private CurrencyView currencyView;

    private CurrencyViewModel currencyViewModel;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this || currencyViewModel != null)
        {
            return;
        }

        SetupCurrencyView();
    }

    private void SetupCurrencyView()
    {
        if (currencyView == null)
        {
            throw new InvalidOperationException(
                "CurrencyView가 연결되지 않았습니다.");
        }

        var playerManager = PlayerManager.Instance;

        if (playerManager == null || playerManager.Player == null)
        {
            throw new InvalidOperationException(
                "UIManager보다 PlayerManager가 먼저 초기화되어야 합니다.");
        }

        var wallet = playerManager.Player.Wallet;
        currencyViewModel = new CurrencyViewModel(wallet);

        try
        {
            currencyView.Setup(currencyViewModel);
        }
        catch
        {
            currencyViewModel.Dispose();
            currencyViewModel = null;
            throw;
        }
    }

    private void OnDestroy()
    {
        if (currencyViewModel == null)
        {
            return;
        }

        if (currencyView != null)
        {
            currencyView.Clear();
        }

        currencyViewModel.Dispose();
        currencyViewModel = null;
    }
}
