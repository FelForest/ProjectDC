using UnityEngine;
using UnityEngine.EventSystems;

public class BulletInventorySlot : BulletSlot, IShowInfo, IPointerClickHandler
{
    // 클릭시 보여줄 총알
    [SerializeField] private ModifiableManager modifiableBullet;
    [SerializeField] private BulletInfoView info;
    
    // 정보 보여주기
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
        info.gameObject.SetActive(true);
        info.Show(_bullet);
    }

    public void HideInfo()
    {
        info.Hide();
        info.gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        modifiableBullet.Setup(_bullet);
    }
}
