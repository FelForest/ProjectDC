using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BulletInventory : MonoBehaviour
{
    [SerializeField] private BulletInventorySlot slotPrefab;
    [SerializeField] private Transform content;
    //[SerializeField] private InventoryInfo inventoryInfo;
    [SerializeField] private ModuleBullet moduleBullet;
    
    private readonly List<BulletInventorySlot> _slots = new List<BulletInventorySlot>();
    
    [SerializeField] InventoryView inventoryView;
    
    public void Init()
    {
        BulletManager.Instance.OnPlayerBulletChanged += UpdateInventory;
        UpdateInventory();
    }
    
    void UpdateInventory()
    {
        ViewUpdate();
    }
    
    void ViewUpdate()
    {
        foreach (var slot in _slots)
        {
            Destroy(slot.gameObject);
        }
        
        _slots.Clear();
        
        foreach (var bullet in BulletManager.Instance.PlayerBullets)
        {
            BulletInventorySlot slot = Instantiate(slotPrefab, content);
            
            slot.Setup(bullet);
            
            _slots.Add(slot);
            
            slot.gameObject.SetActive(true);
        }
    }
}
