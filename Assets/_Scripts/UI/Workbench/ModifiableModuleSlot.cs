using System;
using Module;
using UnityEngine;
using UnityEngine.EventSystems;

public class ModifiableModuleSlot : ModuleSlot, IDropHandler
{
    // 모듈슬롯 설정 되면 소속된 총알에게 알려주기
    public event Action<int, ModuleBase> OnChangeModule;
    
    public int Index { get; set; }

    public void ChangeModule(ModuleBase module)
    {
        Setup(module);
        
        OnChangeModule?.Invoke(Index, module);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (Module != null)
        {
            return;
        }

        var draggedSlot = eventData.pointerDrag?.GetComponent<ModuleInventorySlot>();
        if (draggedSlot == null || draggedSlot.Module == null)
        {
            return;
        }

        var module = draggedSlot.Module;
        ChangeModule(module);
        ModuleManager.Instance.RemoveModule(module);
        draggedSlot.Setup(null);
    }
}
