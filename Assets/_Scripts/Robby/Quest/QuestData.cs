using UnityEngine;
using SerializeReferenceEditor;

[CreateAssetMenu(fileName = "QuestData", menuName = "Data/QuestData")]
public class QuestData : ScriptableObject
{
    [field: SerializeField] public string QuestName { get; private set; }
    [field: SerializeField, Range(1, 5)] public int Rating { get; private set; }
    
    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeField] public string Content { get; private set; }
    [field: SerializeField] public string RewardName { get; private set; }
    [field : SerializeField] public ItemData[] RewardItems { get; private set; }
}
