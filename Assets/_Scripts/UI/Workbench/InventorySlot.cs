using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // 아이템 정보
    protected Item _item;
    
    
    
    // 보여줄 아이콘
    public void SetItem(Item item)
    {
        _item = item;
        Refresh();
    }

    protected virtual void Refresh()
    {
        
    }

    // 정보 보여주기
    public void OnPointerExit(PointerEventData eventData)
    {
        HideInfo();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowInfo();
    }

    protected virtual void ShowInfo()
    {
        
    }

    protected virtual void HideInfo()
    {
        
    }
}
