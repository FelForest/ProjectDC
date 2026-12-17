using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Chamber : MonoBehaviour, IPointerEnterHandler, IDropHandler
{
    // 총알 발사하기
    private Bullet _bullet;
    private ChamberBulletObject _bulletObject;
    
    public bool IsLoaded => _bullet != null;
    public bool IsEmpty => _bullet == null;

    void Start()
    {
        Setup();
    }
    
    
    void Setup()
    {
        _bulletObject = BulletObjectCreator.Instance.CreateBulletObject<ChamberBulletObject>(null, transform, Vector3.zero);
        _bulletObject.Setup(_bullet);
    }

    void Load(Bullet bullet)
    {
        if (IsLoaded)
        {
            Debug.Log("is loaded");
            return;
        }
        
        _bullet = bullet;

        _bulletObject.Setup(_bullet);
    }

    public Bullet Fire()
    {
        var bullet = _bullet;
        if (IsLoaded)
        {
            // 사운드 재생 : 발사
            _bulletObject.Fire();
        }
        else
        {
            // 사운드 재생 : 딸깍
        }

        _bullet = null;
        return bullet;
    }

    public void ResetBattle()
    {
        _bullet = null;
        if (_bulletObject == null)
        {
            return;
        }
        _bulletObject.Fire();
        _bulletObject.Empty();
    }

    public void Empty()
    {
        if (_bulletObject)
        {
            _bulletObject.Empty();
        }
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (IsLoaded || eventData.pointerDrag == null)
        {
            return;
        }

        if (eventData.pointerDrag.TryGetComponent<CartridgeSlot>(out var slot) && slot.Bullet != null)
        {
            Load(slot.RemoveBullet());
        }
    }
}
