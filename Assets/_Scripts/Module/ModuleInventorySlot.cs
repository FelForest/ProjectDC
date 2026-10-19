using Module;
using UnityEngine;
using UnityEngine.EventSystems;

public class ModuleInventorySlot : ModuleSlot, IShowInfo
{
    private ModuleView _moduleView;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowInfo();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideInfo();
    }

    public void ShowInfo()
    {
        
    }

    public void HideInfo()
    {
        
    }

    protected override void RefreshView()
    {
        base.RefreshView();

        if (Module == null)
        {
            gameObject.SetActive(false);
        }
    }
}
