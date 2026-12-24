using System;
using System.Collections.Generic;

[Serializable]
public sealed class PlayerSaveData
{
    public uint PlayerId;

    public int CurrentHealth;
    public int Currency;

    public List<BulletSaveData> Bullets = new();
    public List<uint> InventoryModuleIds = new();
}
