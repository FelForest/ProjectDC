using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardSystem : Singleton<RewardSystem>
{
    public event Action OnRewardFinished;

    // 기본 보상은 총알
    // 정예를 잡으면 모듈 확정 , 일반 잡을 시 계이지가 있어서 그거 만족하면 모듈 추가로 추기

    [SerializeField] private RewardModuleView view1;
    [SerializeField] private RewardModuleView view2;
    [SerializeField] private RewardModuleView view3;

    [SerializeField] private GameObject moduleReward;
    [SerializeField] private TextMeshProUGUI nextBtnText;
    
    public void SetReward()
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
        Hide();
        OnRewardFinished?.Invoke();
    }

    public void Hide()
    {
        if (moduleReward != null)
        {
            moduleReward.SetActive(false);
        }
    }
    
    
}
