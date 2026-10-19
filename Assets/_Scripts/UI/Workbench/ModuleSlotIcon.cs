using Module;
using UnityEngine;
using UnityEngine.UI;

public class ModuleSlotIcon : SlotIcon<ModuleBase>
{
    [SerializeField] Image icon;

    public override void Setup(ModuleBase module)
    {
        icon.sprite = module.Image;
    }
}
