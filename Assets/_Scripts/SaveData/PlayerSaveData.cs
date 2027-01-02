using System;
using Newtonsoft.Json;
using System.Collections.Generic;

[Serializable]
public sealed class PlayerSaveData
{
    [JsonRequired]
    public uint PlayerId;

    [JsonRequired]
    public int CurrentHealth;
    [JsonRequired]
    public int Currency;

    [JsonRequired]
    public List<BulletSaveData> Bullets = new();
    [JsonRequired]
    public List<uint> InventoryModuleIds = new();
}
