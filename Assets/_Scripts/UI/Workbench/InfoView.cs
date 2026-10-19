using System;
using TMPro;
using UnityEngine;

public class InfoView<T> : MonoBehaviour where T : Item
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    
    public virtual void Show(T item)
    {
        title.text = item.Name;
        description.text = item.Description;
    }

    public virtual void Hide()
    {
        title.text = "";
        description.text = "";
        gameObject.SetActive(false);
    }

    public virtual void Init()
    {
        Hide();
    }
}
