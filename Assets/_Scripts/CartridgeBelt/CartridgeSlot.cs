using UnityEngine;

public class CartridgeSlot : SlotBase<Bullet>
{
    // 총알 담기
    // 마우스 위에 올려 놓을시 현재 가지고 있는 총알 정보 보여주기

    public Bullet Bullet { get; private set; }
    private CartridgeBulletObject _bulletObject;
    
    public bool IsEmpty => _bulletObject == null;
    
    public void AddBullet(Bullet bullet)
    {
        if (_bulletObject != null)
        {
            RemoveBullet();
        }
        Bullet = bullet;

        if (bullet != null)
        {
            _bulletObject = BulletObjectCreator.Instance.CreateBulletObject<CartridgeBulletObject>(bullet, transform, Vector3.zero);
            // 이 총알 오브젝트는 슬롯 안에 있음
            _bulletObject.Setup(this);
            if (TryGetComponent(out ObjectDrag drag))
            {
                drag.Object = _bulletObject.gameObject;
            }
        }
    }

    public Bullet RemoveBullet()
    {
        Bullet remove = Bullet;
        Bullet = null;

        if (_bulletObject != null)
        {
            if (TryGetComponent(out ObjectDrag drag))
            {
                drag.Object = null;
            }
            _bulletObject.Release();
            _bulletObject = null;
        }
        return remove;
    }
}
