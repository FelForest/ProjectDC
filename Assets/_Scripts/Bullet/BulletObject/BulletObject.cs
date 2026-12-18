using System;
using UnityEngine;

public class BulletObject : MonoBehaviour, IPoolable<BulletObject>
{
    public Bullet Bullet { get; protected set; }
    public event Action<BulletObject> OnRelease;
    private bool isReleased = true;
    
    public virtual void Setup(Bullet bullet)
    {
        Bullet = bullet;
    }

    public virtual void OnSpawn()
    {
        isReleased = false;
    }

    public virtual void OnDespawn()
    {
        Bullet = null;
    }

    public void Release()
    {
        if (isReleased)
        {
            return;
        }

        isReleased = true;
        OnRelease?.Invoke(this);
    }
}
