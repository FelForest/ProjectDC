using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "GameData/Player")]
public sealed class PlayerData : GameData
{
    [field: SerializeField] public CharacterData CharacterData { get; private set; }
    [field: SerializeField] public BulletSet BulletSet { get; private set; }
    [field: SerializeField] public PlayerObject Prefab { get; private set; }
}
