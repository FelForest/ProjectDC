using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PoolManager : Singleton<PoolManager>
{
    [field: SerializeField] public Transform PoolRoot { get; private set; }

    private readonly Dictionary<Component, Queue<Component>> pools = new();
    private readonly Dictionary<Component, Action> unsubscribe = new();

    private void Start()
    {
        if (Instance != this)
        {
            Destroy(this);
        }
    }

    public bool TryGet<T>(T prefab, out T obj) where T : Component, IPoolable<T>
    {
        if (pools.TryGetValue(prefab, out var pool))
        {
            while (pool.TryDequeue(out var item))
            {
                if (item != null)
                {
                    obj = (T)item;
                    obj.OnSpawn();
                    return true;
                }

                unsubscribe.Remove(item);
            }
        }

        obj = null;
        return false;
    }

    public void Register<T>(T prefab, T obj) where T : Component, IPoolable<T>
    {
        if (unsubscribe.ContainsKey(obj))
        {
            return;
        }

        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new Queue<Component>();
            pools.Add(prefab, pool);
        }

        void ReturnToPool(T instance)
        {
            instance.OnDespawn();
            instance.gameObject.SetActive(false);
            instance.transform.SetParent(PoolRoot, false);
            pool.Enqueue(instance);
        }

        obj.OnRelease += ReturnToPool;
        unsubscribe.Add(obj, () => obj.OnRelease -= ReturnToPool);
    }

    public void Unregister(Component instance)
    {
        if (unsubscribe.Remove(instance, out var detach))
        {
            detach();
        }
    }

    private void OnDestroy()
    {
        foreach (var detach in unsubscribe.Values)
        {
            detach();
        }
        unsubscribe.Clear();
        pools.Clear();
    }
}
