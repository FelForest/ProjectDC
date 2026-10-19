using UnityEngine;

public class QuestRating : MonoBehaviour
{
    [field : SerializeField] public GameObject Start { get; private set; }

    public void Setup(int rating)
    {
        for (int i = 0; i < rating; i++)
        {
            Instantiate(Start, transform);
        }
    }
}
