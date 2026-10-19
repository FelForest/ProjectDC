using UnityEngine;

public class WorkbenchManager : MonoBehaviour
{
    // 소속 오브젝트 초기화 순서를 맞추기 위해 있는 스크립트
    
    // 순서가 필요 없는 것도 있긴 한데, 일단 순서가 필요한 것들을 하나씩 조립해 가기
    
    // 하위 소속
    public ModifiableManager modifiableBullet;
    public BulletInventory bulletInventory;
    
    
    // 다른 객체 소속
    public BulletInfoView bulletInfoView;


    public void Initialize()
    {
        modifiableBullet.Init();
        bulletInfoView.Init();
        bulletInventory.Init();
    }

    void Start()
    {
        Initialize();
    }
}
