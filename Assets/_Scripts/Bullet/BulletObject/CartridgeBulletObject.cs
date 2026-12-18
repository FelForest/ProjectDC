using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CartridgeBulletObject : BulletObject, IShowInfo
{
    public bool IsInCartridge { get; private set; }

    [SerializeField] private SpriteRenderer head;
    [SerializeField] private SpriteRenderer body;

    private CartridgeSlot _slot;

    private Vector3 _defaultPosition;

    private HashSet<Chamber> _overlappingChambers = new HashSet<Chamber>();

    public void Setup(CartridgeSlot slot)
    {
        _slot = slot;
        IsInCartridge = true;
    }

    public override void OnDespawn()
    {
        _slot = null;
        IsInCartridge = false;
        _overlappingChambers.Clear();
        base.OnDespawn();
    }

    public override void Setup(Bullet bullet)
    {
        base.Setup(bullet);
        
        head.color = bullet.HeadColor;
        body.color = bullet.BodyColor;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Chamber") && other.TryGetComponent<Chamber>(out Chamber chamber))
        {
            _overlappingChambers.Add(chamber);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Chamber") && other.TryGetComponent<Chamber>(out Chamber chamber))
        {
            _overlappingChambers.Remove(chamber);
        }
    }
    
    public void ShowInfo()
    {
        if (Bullet != null && IsInCartridge)
        {
            BulletInfoBoard.Instance.Show(Bullet);
        }
    }

    public void HideInfo()
    {
        BulletInfoBoard.Instance.Hide();
    }
    

    void OnMouseDown()
    {
        /*HideInfo();
        IsInCartridge = false;
        _defaultPosition = transform.position;*/
    }

    void OnMouseUp()
    {
        /*Chamber chamber = GetChamber();
        
        IsInCartridge = true;
        transform.position = _defaultPosition;

        if (chamber != null)
        {
            chamber.Load(_slot.RemoveBullet()); ;
        }*/
    }

    Chamber GetChamber()
    {
        Chamber chamber = null;
        float minDistance = float.MaxValue;

        foreach (var overlappingChamber in _overlappingChambers)
        {
            if (overlappingChamber.IsEmpty)
            {
                float distance = Vector3.Distance(transform.position, overlappingChamber.transform.position);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    chamber = overlappingChamber;
                }
                
            }
        }

        return chamber;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }
    
}
