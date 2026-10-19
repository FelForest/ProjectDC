using TMPro;
using UnityEngine;

public class TurninfoView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI turnText;

    void UpdateText()
    {
        turnText.text = TurnSystem.Instance.TurnCount.ToString();
    }
    
}
