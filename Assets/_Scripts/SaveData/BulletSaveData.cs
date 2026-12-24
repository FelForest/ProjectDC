using System;

[Serializable]
public sealed class BulletSaveData
{
    public int BulletId;

    public int[] ModuleIds = Array.Empty<int>();
}
