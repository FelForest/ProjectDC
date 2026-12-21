using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public sealed class PlayerData : ScriptableObject
{
    [field: SerializeField] public CharacterData CharacterData { get; private set; }
    [field: SerializeField] public BulletSet BulletSet { get; private set; }
    [field: SerializeField] public PlayerObject Prefab { get; private set; }
}
