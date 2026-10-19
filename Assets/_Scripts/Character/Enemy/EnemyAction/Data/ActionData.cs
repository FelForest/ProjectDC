using System.Collections.Generic;
using Effects;
using SerializeReferenceEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "ActionData", menuName = "Data/ActionData")]
public class ActionData : ScriptableObject
{
    [field: SerializeReference, SR] public List<Effect> Effects { get; private set; }
}
