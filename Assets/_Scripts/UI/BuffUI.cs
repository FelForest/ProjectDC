using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffUI : MonoBehaviour
{
    // 버퍼의 이미지 및 숫자 관리용
    private Image _image;
    private TextMeshProUGUI _stack;

    public void OnStackChanged(int stack)
    {
        _stack.text = stack.ToString();
    }

    public void Initialize(Sprite sprite)
    {
        _image = GetComponentInChildren<Image>();
        _image.sprite = sprite;
        
        _stack = GetComponentInChildren<TextMeshProUGUI>();
    }
}
