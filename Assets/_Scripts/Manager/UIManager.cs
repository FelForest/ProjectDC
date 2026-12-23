using System;
using UnityEngine;

public sealed class UIManager : Singleton<UIManager>
{
    [Header("Player UI")]
    [SerializeField] private CurrencyView currencyView;
    [SerializeField] private HPPlayerUI playerHealthView;

    private CurrencyViewModel currencyViewModel;
    private PlayerHealthViewModel playerHealthViewModel;

    public override void Setup()
    {
        base.Setup();

        if (Instance != this || currencyViewModel != null)
        {
            return;
        }

        var playerManager = PlayerManager.Instance;

        if (playerManager == null || playerManager.Player == null)
        {
            throw new InvalidOperationException(
                "UIManager보다 PlayerManager가 먼저 초기화되어야 합니다.");
        }

        var player = playerManager.Player;

        try
        {
            SetupCurrencyView(player);
            SetupPlayerHealthView(player);
        }
        catch
        {
            ClearViews();
            throw;
        }
    }

    private void SetupCurrencyView(Player player)
    {
        if (currencyView == null)
        {
            throw new InvalidOperationException(
                "CurrencyView가 연결되지 않았습니다.");
        }

        currencyViewModel = new CurrencyViewModel(player.Wallet);
        currencyView.Setup(currencyViewModel);
    }

    private void SetupPlayerHealthView(Player player)
    {
        if (playerHealthView == null)
        {
            throw new InvalidOperationException(
                "HPPlayerUI가 연결되지 않았습니다.");
        }

        var health = player.Stat.GetStat<HealthStat>();

        playerHealthViewModel = new PlayerHealthViewModel(health);
        playerHealthView.Setup(playerHealthViewModel);
    }

    private void ClearViews()
    {
        if (currencyView != null)
        {
            currencyView.Clear();
        }

        if (playerHealthView != null)
        {
            playerHealthView.Clear();
        }

        currencyViewModel?.Dispose();
        currencyViewModel = null;

        playerHealthViewModel?.Dispose();
        playerHealthViewModel = null;
    }

    private void OnDestroy()
    {
        ClearViews();
    }
}
