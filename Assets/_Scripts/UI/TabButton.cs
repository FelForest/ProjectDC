using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(LayoutElement))]
public class TabButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private LayoutElement layoutElement;
    [SerializeField] private Image icon;

    [Header("Height")]
    [SerializeField] private float selectedHeight = 100f;
    [SerializeField] private float unselectedHeight = 70f;

    [Header("Icon Color")]
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = Color.gray;

    internal Button TargetButton => button;
    internal bool IsConfigured => button != null && layoutElement != null /*&& icon != null*/;

    private void Reset()
    {
        button = GetComponent<Button>();
        layoutElement = GetComponent<LayoutElement>();
    }

    public void AddListener(UnityAction action)
    {
        button.onClick.AddListener(action);
    }

    public void RemoveListener(UnityAction action)
    {
        if (button != null)
        {
            button.onClick.RemoveListener(action);
        }
    }

    public void SetSelected(bool selected)
    {
        button.interactable = !selected;
        layoutElement.preferredHeight = selected ? selectedHeight : unselectedHeight;
        //icon.color = selected ? selectedColor : unselectedColor;
    }
}
