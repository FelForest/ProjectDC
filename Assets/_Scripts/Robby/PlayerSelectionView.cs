using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerSelectionView : MonoBehaviour
{
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TextMeshProUGUI playerName;
    [SerializeField] private Image portrait;
    [SerializeField] private TextMeshProUGUI bulletCount;

    public PlayerData SelectedPlayer { get; private set; }

    public void Select(PlayerData data)
    {
        if (data == null || data.CharacterData == null || data.BulletSet == null)
        {
            Debug.LogWarning("선택할 플레이어 데이터가 누락되었습니다.", this);
            return;
        }

        SelectedPlayer = data;
        Setup(data);
        infoPanel.SetActive(true);
    }

    private void Setup(PlayerData data)
    {
        CharacterData character = data.CharacterData;
        playerName.text = string.IsNullOrWhiteSpace(character.Name)
            ? data.name
            : character.Name;
        portrait.sprite = character.Image;
        portrait.enabled = character.Image != null;
        bulletCount.text = $"시작 총알 {data.BulletSet.Bullets.Count}발";
    }
}
