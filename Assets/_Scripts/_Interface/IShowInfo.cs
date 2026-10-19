using UnityEngine;
using UnityEngine.EventSystems;

public interface IShowInfo : IPointerEnterHandler, IPointerExitHandler
{
    // 정보 보여주고 숨기기
    
    void ShowInfo();
    
    void HideInfo();
    
    
}
