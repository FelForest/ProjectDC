using System.Collections.Generic;
using Module;
using UnityEngine;

public class ModuleManager : Singleton<ModuleManager>
{
    [SerializeField] private ModuleData[] moduleData;
    public List<ModuleBase> Modules { get; private set; }
    
    public override void Setup()
    {
        base.Setup();
        CreateModules();
    }

    void CreateModules()
    {
        Modules = new List<ModuleBase>();
        
        foreach (ModuleData data in moduleData)
        {
            Modules.Add(new ModuleBase(data));
        }
    }

    public bool RemoveModule(ModuleBase module)
    {
        return Modules.Remove(module);
    }

    public void AddModule(ModuleBase module)
    {
        Modules.Add(module);
    }
}
