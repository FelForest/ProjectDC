using System;

public interface IPoolable<T>
{
    event Action<T> OnRelease;

    void OnSpawn();
    void OnDespawn();
    void Release();
}
