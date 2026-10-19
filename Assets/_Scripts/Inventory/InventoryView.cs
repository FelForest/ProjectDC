using UnityEditor.UIElements;
using UnityEngine;

public class InventoryView : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private InventorySlotView inventorySlotViewPrefab;

    private Canvas dragLayer;

    public void Setup(Inventory inventory)
    {
        for (int i = 0; i < inventory.Items.Count; i++)
        {
            InventorySlotView slotView = Instantiate(inventorySlotViewPrefab, content);
            //slotView.OnItemChanged += inventory.AddItem;
            
            slotView.Setup(inventory.Items[i], dragLayer);
            
            
        }
    }
    
    
}
