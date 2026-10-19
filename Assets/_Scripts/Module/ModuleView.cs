using System;
using UnityEngine;
using Module;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ModuleView : MonoBehaviour
{
    [field: SerializeField] private Image image;
    // 일단 
    
    private ModuleBulletSlot _slot;
    
    private ModuleBase _module;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    public void Setup(ModuleBase module)
    {
        _module =  module;

        if (_module != null)
        {
            image.sprite = _module.Image;
        }
        else
        {
            Debug.LogWarning("Module image is null");
        }
    }

    void CheckModuleSlot()
    {
        if (_slot == null)
        {
            return;
        }
        
        _slot.Setup(_module);
    }
}
