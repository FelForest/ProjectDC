using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BulletInfoContent : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI descriptionPrefab;
    
    private List<TextMeshProUGUI> descriptions;
    
    // 외부에서 설명 추가할 떄 자식으로 TextMeshProUGUI 생성 및 텍스트 설정

    void Awake()
    {
        descriptions = new List<TextMeshProUGUI>();
    }
    
    public void SetText(string text)
    {
        if (text == null)
        {
            return;
        }
        TextMeshProUGUI description = Instantiate(descriptionPrefab, transform);
        description.text = text;
        descriptions.Add(description);
    }

    public void ClearDescription()
    {
        foreach (var t in descriptions)
        {
            Destroy(t.gameObject);
        }
        descriptions.Clear();
    }
}
