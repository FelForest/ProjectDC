using UnityEngine;
using UnityEngine.EventSystems;

public class SlotBase<T> : MonoBehaviour where T : Item
{
    // 매우 기초적인 슬롯
    protected Item Item;

    public virtual void Setup(T item)
    {
        Item = item;
    }
    
    protected virtual void RefreshView()
    {
        
    }
}
