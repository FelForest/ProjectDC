using System.Collections.Generic;
using Module;

public class ModuleManager : Singleton<ModuleManager>
{
    public List<ModuleBase> Modules { get; private set; }

    public void Setup(
        IReadOnlyList<uint> moduleIds,
        GameDatabase database)
    {
        base.Setup();

        if (Instance != this)
        {
            return;
        }

        Modules = new List<ModuleBase>(moduleIds.Count);

        foreach (uint id in moduleIds)
        {
            ModuleData data = database.GetRequiredData<ModuleData>(id);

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
