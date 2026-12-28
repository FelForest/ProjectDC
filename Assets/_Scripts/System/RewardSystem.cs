using System;
using System.Collections.Generic;
using Module;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardSystem : Singleton<RewardSystem>
{
    private const uint TestBulletId = 101;
    private const int TestBulletPrice = 10;

    public event Action OnRewardFinished;
    public event Action<IReadOnlyList<uint>> OnRewardPresented;
    public event Action<uint, int> OnBulletRewardPresented;

    public BulletData CurrentBullet { get; private set; }
    public int BulletPrice { get; private set; }

    // 기본 보상은 총알
    // 정예를 잡으면 모듈 확정 , 일반 잡을 시 계이지가 있어서 그거 만족하면 모듈 추가로 추기

    [SerializeField] private RewardModuleView view1;
    [SerializeField] private RewardModuleView view2;
    [SerializeField] private RewardModuleView view3;

    [SerializeField] private GameObject moduleReward;
    [SerializeField] private TextMeshProUGUI nextBtnText;
    
    public void SetReward()
    {
        GameDatabase database = GameManager.Instance.Database;

        // TODO: RewardManager에서 방 시드와 희귀도별 확률로 총알을 추첨한다.
        BulletData bulletData =
            database.GetRequiredData<BulletData>(TestBulletId);

        // TODO: 고정 테스트 가격을 상품별 가격 산정 로직으로 교체한다.
        SetBulletReward(bulletData, TestBulletPrice);

        OnBulletRewardPresented?.Invoke(
            CurrentBullet.Id,
            BulletPrice);
    }

    public void SetBulletReward(BulletData data, int price)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        CurrentBullet = data;
        BulletPrice = price;
    }

    public bool TryBuyBullet()
    {
        if (CurrentBullet == null)
        {
            return false;
        }

        Player player = PlayerManager.Instance.Player;

        if (player.Wallet.Currency < BulletPrice)
        {
            return false;
        }

        Bullet bullet = new Bullet(CurrentBullet);

        BulletData data = CurrentBullet;
        CurrentBullet = null;

        if (!player.Wallet.TrySpend(BulletPrice))
        {
            CurrentBullet = data;
            return false;
        }

        player.Pile.AddBullet(bullet);

        FinishReward();

        return true;
    }

    public void SetModuleReward()
    {
        // TODO: 개별 무작위 호출을 방 시드와 희귀도별 확률을 사용하는 모듈 추첨으로 교체한다.
        ModuleBase first = RewardManager.Instance.GetRandomModule();
        ModuleBase second = RewardManager.Instance.GetRandomModule();
        ModuleBase third = RewardManager.Instance.GetRandomModule();

        view1.Setup(first);
        view2.Setup(second);
        view3.Setup(third);

        moduleReward.SetActive(true);

        uint[] rewardIds = new uint[]
        {
            first.DataId,
            second.DataId,
            third.DataId
        };

        OnRewardPresented?.Invoke(rewardIds);
    }

    public void HideModuleReward()
    {
        /*view1.gameObject.SetActive(false);
        view2.gameObject.SetActive(false);
        view3.gameObject.SetActive(false);
        */
        FinishReward();
        
    }
    
    public void FinishReward()
    {
        Hide();
        OnRewardFinished?.Invoke();
    }

    public void Hide()
    {
        CurrentBullet = null;
        BulletPrice = 0;

        if (moduleReward != null)
        {
            moduleReward.SetActive(false);
        }
    }
    
    
}
