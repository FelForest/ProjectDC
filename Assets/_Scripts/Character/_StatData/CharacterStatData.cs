using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterStatData : ScriptableObject
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Image { get; private set; }

    public abstract IReadOnlyList<StatDataBase> Stats { get; }
}
