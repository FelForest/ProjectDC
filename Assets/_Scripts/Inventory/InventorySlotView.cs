using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotView : MonoBehaviour , IDropHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image itemIcon;
    private Canvas dragCanvas;
    private Item item;
    
    public event Action<Item, Item> OnItemChanged;
    
    public void Setup(Item inputItem, Canvas canvas)
    {
        item = inputItem;
        dragCanvas = canvas;
    }

    public void Setup(Item inputItem)
    {
        item = inputItem;
        if (item != null)
        {
            itemIcon.sprite = item.Image;
            itemIcon.gameObject.SetActive(true);
            return;
        }
        
        itemIcon.gameObject.SetActive(false);
    }

    public virtual void OnDrop(PointerEventData eventData)
    {
        if (item != null)
        {
            return;
        }

        var source = eventData.pointerDrag?.GetComponent<InventorySlotView>();
        if (source == null || source == this || source.item == null)
        {
            return;
        }

        Setup(source.item);
        source.Setup(null);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (item != null)
        {
            itemIcon.transform.SetParent(dragCanvas.transform);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (item != null)
        {
            itemIcon.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        itemIcon.transform.SetParent(transform);
        itemIcon.transform.localPosition = Vector3.zero;
        if (item == null)
        {
            itemIcon.gameObject.SetActive(false);
        }
    }

    /*void SwapItem(SlotBase otherSlotView)
    {
        
    }*/
}
