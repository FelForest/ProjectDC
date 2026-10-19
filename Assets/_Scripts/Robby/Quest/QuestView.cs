using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI contents;
    [SerializeField] private Image image;
    [SerializeField] private QuestRating rating;
    [SerializeField] private QuestReward reward;
    
    public void Setup(QuestData data)
    {
        title.text = data.QuestName;
        contents.text = data.Content;
        image.sprite = data.Image;
        rating.Setup(data.Rating);
        reward.Setup(data.RewardItems);
    }
    
    [Header("Test")]
    public QuestData test;

    void Start()
    {
        Setup(test);
    }
}
