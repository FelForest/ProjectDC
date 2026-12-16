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
        var dragCamera = Camera.main;
        Vector3 pointerPosition = eventData.position;
        pointerPosition.z = dragCamera.WorldToScreenPoint(Object.transform.position).z;
        Object.transform.position = dragCamera.ScreenToWorldPoint(pointerPosition);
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
