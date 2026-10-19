using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public SlotIcon _icon;
    private Vector3 OriginalPosition;
    public GameObject dragCanvas;
    private GameObject OriginCanvas;
    void Awake()
    {
        _icon = GetComponentInChildren<SlotIcon>();
        OriginalPosition = _icon.transform.localPosition;
        OriginCanvas = gameObject;
    }
    
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        _icon.transform.SetParent(dragCanvas.transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _icon.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _icon.transform.SetParent(OriginCanvas.transform);
        _icon.transform.localPosition = OriginalPosition;
    }
}
