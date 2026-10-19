using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks.Triggers;
using UnityEngine;
using UnityEngine.UI;

public class BulletObjectCreator : Singleton<BulletObjectCreator>
{
    [SerializeField] private CartridgeBulletObject cartridgeBulletObject;
    [SerializeField] private ChamberBulletObject chamberBulletObjectPrefab;
    [SerializeField] private ShootingBulletObject shootingBulletObjectPrefab;
    [SerializeField] private ModuleBullet moduleBulletObjectPrefab;

    private Dictionary<Type, BulletObject> _prefabMap = new Dictionary<Type, BulletObject>();

    public override void Setup()
    {
        base.Setup();
        
        // 사전 추가
        _prefabMap.Add(typeof(CartridgeBulletObject), cartridgeBulletObject);
        _prefabMap.Add(typeof(ChamberBulletObject), chamberBulletObjectPrefab);
        _prefabMap.Add(typeof(ShootingBulletObject), shootingBulletObjectPrefab);
    }

    public T CreateBulletObject<T>(Bullet bullet, Transform parent = null, Vector3 localPosition = default) where T : BulletObject
    {
        if (!_prefabMap.TryGetValue(typeof(T), out BulletObject prefab))
        {
            Debug.LogError($"[BulletObjectCreator] No prefab registered for type {typeof(T)}");
            return null;
        }
        T bulletObject = Instantiate(prefab) as T;
        
        if (bulletObject != null)
        {
            bulletObject.transform.SetParent(parent,false);
            bulletObject.Setup(bullet);
            bulletObject.transform.localPosition = localPosition;
            
        }
        
        return bulletObject;
    }
}
