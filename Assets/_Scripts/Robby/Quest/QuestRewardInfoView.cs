using TMPro;
using UnityEditor.Search;
using UnityEngine;

public class QuestRewardInfoView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI description;
    
    public void Show(ItemData itemData, Vector3 position)
    {
        gameObject.SetActive(true);
        Setup(itemData);
        transform.position = position;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void Setup(ItemData itemData)
    {
        title.text = itemData.Name;
        description.text = itemData.Description;
    }
}
