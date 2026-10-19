using Module;
using UnityEngine;
using UnityEngine.EventSystems;

public class ModuleSlot : SlotBase<ModuleBase>
{
    protected ModuleBase _module;
    [SerializeField] protected ModuleSlotIcon icon;
    
    public ModuleBase Module => _module;

    public override void Setup(ModuleBase module)
    {
        base.Setup(module);
        _module = module;
        RefreshView();
    }

    protected override void RefreshView()
    {
        if (_module != null)
        {
            icon.Setup(_module);
            icon.gameObject.SetActive(true);
        }
        else
        {
            icon.gameObject.SetActive(false);
        }
    }
}
