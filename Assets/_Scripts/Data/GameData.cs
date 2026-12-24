using UnityEngine;

public abstract class GameData : ScriptableObject
{
    public const uint NoneId = 0;

    [field: SerializeField]
    public uint Id { get; private set; }
}
