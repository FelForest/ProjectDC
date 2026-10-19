using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectDrag : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public event Action OnDragEnd;

    public GameObject Object;
    
    private Vector3 _startPosition;

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = Camera.main.WorldToScreenPoint(Object.transform.position).z;
        Object.transform.position = Camera.main.ScreenToWorldPoint(mousePosition);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _startPosition = Object.transform.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        OnDragEnd?.Invoke();
        Object.transform.position = _startPosition;
    }
}
