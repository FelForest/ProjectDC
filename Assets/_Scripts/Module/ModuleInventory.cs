using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ModuleInventory : MonoBehaviour, IDropHandler
{
    [SerializeField] private ModuleInventorySlot slotPrefab;
    [SerializeField] private Transform content;
    
    private List<ModuleInventorySlot> _slots = new List<ModuleInventorySlot>();

    void Start()
    {
        UpdateInventory();
    }

    public void UpdateInventory()
    {
        foreach (var slot in _slots)
        {
            Destroy(slot.gameObject);
        }
        
        _slots.Clear();
        
        foreach (var module in ModuleManager.Instance.Modules)
        {
            ModuleInventorySlot slot = Instantiate(slotPrefab, content);

            slot.Setup(module);
            slot.gameObject.SetActive(true);
            _slots.Add(slot);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        var draggedSlot = eventData.pointerDrag?.GetComponent<ModifiableModuleSlot>();

        if (draggedSlot != null && draggedSlot.Module != null)
        {
            // 슬롯 추가
            ModuleManager.Instance.AddModule(draggedSlot.Module);
            draggedSlot.ChangeModule(null);
            
            UpdateInventory();
        }
    }
}
