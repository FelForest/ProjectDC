using System.Collections.Generic;
using UnityEngine;

public class SingletonManager : Singleton<SingletonManager>
{
    // 싱글톤을 관리하는 싱글톤
    // 싱글톤 순서를 정하기 위해서 사용함
    
    [SerializeField] List<SingletonBase> singletons;

    void Awake()
    {
        Setup();

        foreach (SingletonBase s in singletons)
        {
            s.Setup();
        }
    }
}
