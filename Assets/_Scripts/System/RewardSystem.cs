using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardSystem : Singleton<RewardSystem>
{
    private BattleSystem _battleSystem;

    void OnEnable()
    {
        _battleSystem = FindFirstObjectByType<BattleSystem>();
        if (_battleSystem != null)
        {
            _battleSystem.OnVictory += SetReward;
        }
    }

    void OnDisable()
    {
        if (_battleSystem != null)
        {
            _battleSystem.OnVictory -= SetReward;
        }
    }
    // 기본 보상은 총알
    // 정예를 잡으면 모듈 확정 , 일반 잡을 시 계이지가 있어서 그거 만족하면 모듈 추가로 추기

    [SerializeField] private RewardModuleView view1;
    [SerializeField] private RewardModuleView view2;
    [SerializeField] private RewardModuleView view3;

    [SerializeField] private GameObject moduleReward;
    [SerializeField] private TextMeshProUGUI nextBtnText;
    
    void SetReward()
    {
        //SetBulletReward();
        
        // 버튼 텍스트 바꾸기
        if (nextBtnText != null)
        {
            nextBtnText.text = "Skip";
        }
        SetModuleReward();
    }

    void SetBulletReward()
    {
        
    }

    public void SetModuleReward()
    {
        view1.Setup(RewardManager.Instance.GetRandomModule());
        view2.Setup(RewardManager.Instance.GetRandomModule());
        view3.Setup(RewardManager.Instance.GetRandomModule());
        
        moduleReward.SetActive(true);
        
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
        moduleReward.SetActive(false);
    }
    
    
}
