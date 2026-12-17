using TMPro;
using UnityEngine;

public class TurninfoView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI turnText;
    [SerializeField] private BattleRoomView battleView;

    public void UpdateText()
    {
        if (turnText != null)
        {
            turnText.text = battleView?.CurrentBattle?.Turns.TurnCount.ToString() ?? string.Empty;
        }
    }
}
