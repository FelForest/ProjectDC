using System;

[Serializable]
public sealed class BulletSaveData
{
    public uint BulletId;

    public uint[] ModuleIds = Array.Empty<uint>();
}
