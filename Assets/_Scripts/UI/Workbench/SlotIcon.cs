using Module;
using UnityEngine;

public class SlotIcon<T> : SlotIcon where T : Item
{
    public virtual void Setup(T itemIcon)
    {
        
    }
}

public class SlotIcon : MonoBehaviour
{

}
