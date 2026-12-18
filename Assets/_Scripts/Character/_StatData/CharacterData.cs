using System.Collections.Generic;
using SerializeReferenceEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Scriptable Objects/CharacterData")]
public sealed class CharacterData : ScriptableObject
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeField] public HealthStatData Health { get; private set; } = new();

    [SerializeReference, SR] private List<StatDataBase> stats = new();

    public IReadOnlyList<StatDataBase> Stats => stats;
}
