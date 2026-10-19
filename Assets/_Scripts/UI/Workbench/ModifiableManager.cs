using UnityEngine;

public class ModifiableManager : MonoBehaviour
{
    // 모듈 슬롯 관리
    // 모듈 슬롯 해제, 교환
    // 선택된 모듈 확인
    
    public ModifiableModuleSlot[] modules = new ModifiableModuleSlot[3];
    private ModifiableBulletSlot _bullet;
    
    public void Init()
    {
        _bullet = GetComponentInChildren<ModifiableBulletSlot>();
        
        for (int i = 0; i < modules.Length; i++)
        {
            modules[i].gameObject.SetActive(false);
            modules[i].Index = i;

            modules[i].OnChangeModule += _bullet.ChangeModule;
        }
    }

    public void Setup(Bullet bullet)
    {
        _bullet.Setup(bullet);
        
        // 기존에 있는 모듈슬롯 다 비활성화
        for (int i = 0; i < modules.Length; i++)
        {
            modules[i].gameObject.SetActive(false);
        }

        if (bullet != null)
        {
            for (int i = 0; i < bullet.Modules.Length; i++)
            {
                modules[i].Setup(bullet.Modules[i]);
                modules[i].gameObject.SetActive(true);
            }
        }
    }
}
