using UnityEngine;
using Module;

public class RewardManager : Singleton<RewardManager>
{
    [SerializeField] private ModuleData[] moduleDataPool;
    
    public ModuleBase GetRandomModule()
    {
        ModuleData data = moduleDataPool[Random.Range(0, moduleDataPool.Length)];
        return new ModuleBase(data);
    }
}
