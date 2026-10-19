using TMPro;
using UnityEngine;
using Module;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RewardModuleView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    
    private ModuleBase _module;

    public void Setup(ModuleBase module)
    {
        _module = module;
        icon.sprite = _module.Image;
        title.text = _module.Name;
        description.text = _module.Description;
        
        gameObject.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("OnPointerEnter");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("OnPointerExit");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ModuleManager.Instance.AddModule(_module);
        RewardSystem.Instance.HideModuleReward();
    }
}
