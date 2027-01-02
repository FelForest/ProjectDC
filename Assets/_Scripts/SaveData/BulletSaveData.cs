using System;
using Newtonsoft.Json;

[Serializable]
public sealed class BulletSaveData
{
    [JsonRequired]
    public uint BulletId;

    [JsonRequired]
    public uint[] ModuleIds = Array.Empty<uint>();
}
