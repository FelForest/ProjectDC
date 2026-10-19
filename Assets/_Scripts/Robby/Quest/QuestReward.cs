using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class QuestReward : MonoBehaviour
{
    [field: SerializeField] private RewardItemIcon icon;
    [field: SerializeField] private QuestRewardInfoView view;
    
    private List<RewardItemIcon> icons = new();
    
    public void Setup(ItemData[] items)
    {
        if (icons != null)
        {
            foreach (var image in icons)
            {
                Destroy(image.gameObject);
            }
            icons.Clear();
        }
        else
        {
            icons = new List<RewardItemIcon>();
        }
        
        foreach (ItemData item in items)
        {
            RewardItemIcon itemIcon = Instantiate(icon, transform);
            itemIcon.Setup(item);
            
            
            // 이번트 등록
            itemIcon.OnIconEnter += ShowItemInfo;
            itemIcon.OnIconExit += HideItemInfo;
            
            
            icons.Add(itemIcon);
        }
    }

    void ShowItemInfo(ItemData item, Vector3 position)
    {
        view.Show(item, position);
    }

    void HideItemInfo()
    {
        view.Hide();
    }
}
