using System.Collections.Generic;
using Effects;
using SerializeReferenceEditor;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "ModuleData", menuName = "GameData/Module")]
[System.Serializable]
public class ModuleData : ItemData
{
    // 이펙트
    [field : SerializeReference, SR] public List<Effect>Effects {get; private set;}
}
