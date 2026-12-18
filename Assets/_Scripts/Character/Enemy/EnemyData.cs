using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Data/EnemyData")]
public sealed class EnemyData : ScriptableObject
{
    [field: SerializeField]
    public CharacterData CharacterData { get; private set; }

    [field: SerializeField]
    public Enemy Prefab { get; private set; }
}
