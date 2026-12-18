using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PoolManager))]
public class BulletObjectCreator : Singleton<BulletObjectCreator>
{
    [SerializeField] private CartridgeBulletObject cartridgeBulletObject;
    [SerializeField] private ChamberBulletObject chamberBulletObjectPrefab;
    [SerializeField] private ShootingBulletObject shootingBulletObjectPrefab;
    [SerializeField] private ModuleBullet moduleBulletObjectPrefab;

    private readonly Dictionary<Type, BulletObject> _prefabMap = new();
    private PoolManager poolManager;

    public override void Setup()
    {
        base.Setup();
        poolManager = GetComponent<PoolManager>();
        _prefabMap.Clear();
        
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
        if (!poolManager.TryGet(prefab, out var obj))
        {
            // 비활성 루트에서 생성해 첫 대여도 Setup 이후에 OnEnable을 호출한다.
            obj = Instantiate(prefab, poolManager.PoolRoot, false);
            obj.gameObject.SetActive(false);
            poolManager.Register(prefab, obj);
        }

        obj.transform.SetParent(parent, false);
        obj.transform.SetLocalPositionAndRotation(localPosition, prefab.transform.localRotation);
        obj.transform.localScale = prefab.transform.localScale;
        obj.OnSpawn();
        obj.Setup(bullet);
        obj.gameObject.SetActive(true);
        return (T)obj;
    }
}
