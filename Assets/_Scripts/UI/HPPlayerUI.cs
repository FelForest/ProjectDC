using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HPPlayerUI : HPUI
{
    [SerializeField] private TextMeshProUGUI textMesh;
    [SerializeField] private Slider slider;
    
    protected override void UpdateHP()
    {
        textMesh.text = CurrentHealth + " / " + MaxHealth;
        var currentHealth = MaxHealth > 0 ? (float)CurrentHealth / MaxHealth : 0f;
        slider.value = currentHealth;
    }
}
