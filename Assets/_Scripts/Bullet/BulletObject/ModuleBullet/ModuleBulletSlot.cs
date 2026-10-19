using System;
using UnityEngine;
using Module;
using UnityEngine.EventSystems;

public class ModuleBulletSlot : ModuleSlot
{
    public int SlotNumber { get; private set; }

    public event Action<int, ModuleBase> OnModuleChanged;
    
    private ModuleView _moduleView;
    
    public void Setup(int number)
    {
        gameObject.SetActive(true);
        SlotNumber = number;
    }

    public override void Setup(ModuleBase module)
    {
        base.Setup(module);
        
        ModuleManager.Instance.RemoveModule(module);
        OnModuleChanged?.Invoke(SlotNumber, _module);
    }
    
    
    
    /*protected override void RefreshView()
    {
        if (SlotItem)
        {
            Destroy(SlotItem);
        }

        if (_module == null)
        {
            return;
        }
        
        _moduleView = Instantiate(moduleViewPrefab, transform);
        SlotItem = _moduleView.gameObject;
        _moduleView.Setup(_module);
    }
    
    protected override void SwapItem(SlotBase slot)
    {
        var changeSlot = slot.GetComponent<ModuleSlotBase>();

        if (changeSlot)
        {
            var temp = changeSlot.Module;
            changeSlot.Setup(_module);
            
            Setup(temp);
            
            
        }
    }*/
}
