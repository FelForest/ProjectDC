using Module;
using UnityEngine;

public class ModifiableBulletSlot : BulletSlot
{
    // 모듈쪽 관련 어쩌구 저쩌구

    public void ChangeModule(int index , ModuleBase module)
    {
        _bullet.SetModule(index, module);
        RefreshView();
    }
}
