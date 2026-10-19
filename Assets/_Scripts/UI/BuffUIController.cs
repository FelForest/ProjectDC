using System.Collections.Generic;
using UnityEngine;

public class BuffUIController : MonoBehaviour
{
    // 컨트롤러에 있는 거 받아와서 UI 업데이트 하는 용도
    
    // 버프 넣어놓은 컨테이너
    private Dictionary<BuffData, BuffUI> _buffUIs = new();
    public BuffUI buffUI;

    public void OnBuffChanged(BuffBase buffBase)
    {
        BuffUI newBuffUI;
        if (_buffUIs.TryGetValue(buffBase.Data, out var i))
        {
            newBuffUI = i;
            
        }
        else
        {
            newBuffUI = Instantiate(buffUI, transform);
            newBuffUI.Initialize(buffBase.Icon);
            _buffUIs.Add(buffBase.Data, newBuffUI);
        }
        
        newBuffUI.OnStackChanged(buffBase.Stack);
    }

    public void OnBuffRemoved(BuffBase buffBase)
    {
        if (_buffUIs.ContainsKey(buffBase.Data))
        {
            Destroy(_buffUIs[buffBase.Data].gameObject);
            _buffUIs.Remove(buffBase.Data);
        }
    }
}
