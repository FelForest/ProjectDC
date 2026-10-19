using System.Collections.Generic;
using Effects;
using SerializeReferenceEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffData", menuName = "Data/BuffData")]
public class BuffData : ScriptableObject
{
    public Sprite Icon;
    public string BuffName;
    public string Description;
    public BuffTiming Timing = BuffTiming.Before;
    [Min(0)] public int StackDecreasePerExecution = 1;
    [field : SerializeReference, SR] public List<Effect> Effects;
}
