using TMPro;
using UnityEngine;

public class HPEnemyUI : HPUI
{
    [SerializeField] private TextMeshProUGUI textMesh;

    protected override void UpdateHP()
    {
        textMesh.text = CurrentHealth.ToString();
    }
}
