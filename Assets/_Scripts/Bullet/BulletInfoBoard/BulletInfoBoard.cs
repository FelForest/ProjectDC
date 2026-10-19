using System;
using TMPro;
using UnityEngine;

public class BulletInfoBoard : Singleton<BulletInfoBoard>
{
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private BulletInfoContent statDescription;
    [SerializeField] private BulletInfoContent moduleDescription;
    [SerializeField] private BulletInfoContent effectDescription;
    [SerializeField] private GameObject board;
    
    private void Start()
    {
        Active(false);
    }

    public void Show(Bullet bullet)
    {
        if (bullet == null)
        {
            return;
        }
    
        // 위치 업데이트
        if (isActiveAndEnabled)
        {
            return;
        }
        //Vector3 MousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Active(true);
        title.text = bullet.Name;
        statDescription.SetText(bullet.Description);
        
        foreach(var module in bullet.Modules)
        {
            if (module != null)
            {
                moduleDescription.SetText(module.Description);
            }
            
        }
    }

    public void Hide()
    {
        statDescription.ClearDescription();
        moduleDescription.ClearDescription();
        effectDescription.ClearDescription();
        
        Active(false);
        
        
    }

    void Active(bool active)
    {
        board.SetActive(active);
    }
}
