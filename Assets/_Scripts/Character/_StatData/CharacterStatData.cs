using UnityEngine;

public class CharacterStatData : ScriptableObject
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Image { get; private set; }
    
    [field: SerializeField] public int MaxHealth { get; private set; }
}
