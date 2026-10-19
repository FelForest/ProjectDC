using UnityEngine;

public abstract class SingletonBase : MonoBehaviour
{
    public abstract void Setup();
}

public abstract class Singleton<T> : SingletonBase
where T : Singleton<T>
{
    public static T Instance { get; private set; }

    public override void Setup()
    {
        if (Instance != null && Instance != this as T)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this as T;
    }
}
