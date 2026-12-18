using System;
using UnityEngine;
using Module;
using UnityEngine.UI;

public class ModuleBullet : SlotBase<Bullet>
{
    // 가지고 있는 슬롯에 맞춰서 함수 호출 시키면 될듯
    
    public Image HeadImage;
    public Image BodyImage;
    
    public ModuleBulletSlot[] modules = new ModuleBulletSlot[3];
    
    private Bullet _bullet;
    
    public override void  Setup(Bullet bullet)
    {
        if (_bullet != null)
        {
            for (int i = 0; i < _bullet.Modules.Count; i++)
            {
                modules[i].OnModuleChanged -= _bullet.SetModule;
                modules[i].gameObject.SetActive(false);
            }
        }
        
        _bullet = bullet;
        
        HeadImage.color = bullet.HeadColor;
        BodyImage.color = bullet.BodyColor;
        
        for (int i = 0; i < bullet.Modules.Count; i++)
        {
            modules[i].Setup(i);
            modules[i].OnModuleChanged += bullet.SetModule;
            modules[i].Setup(bullet.Modules[i]);
        }
        
        gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        if (_bullet == null)
        {
            return;
        }
        for (int i = 0; i < _bullet.Modules.Count; i++)
        {
            modules[i].OnModuleChanged -= _bullet.SetModule;
        }
    }
}
