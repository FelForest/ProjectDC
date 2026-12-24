using System;
using System.Collections.Generic;

[Serializable]
public sealed class PlayerSaveData
{
    public int PlayerId;

    public int CurrentHealth;
    public int Currency;

    public List<BulletSaveData> Bullets = new();
    public List<int> InventoryModuleIds = new();
}
