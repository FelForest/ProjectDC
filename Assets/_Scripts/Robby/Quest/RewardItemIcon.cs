using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RewardItemIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image image;
    private ItemData item;
    
    public event Action<ItemData, Vector3> OnIconEnter;
    public event Action OnIconExit;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Setup(ItemData itemData)
    {
        item = itemData;
        image.sprite = item.Image;
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("OnPointerEnter");
        OnIconEnter?.Invoke(item, eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("OnPointerExit");
        OnIconExit?.Invoke();
    }
}
