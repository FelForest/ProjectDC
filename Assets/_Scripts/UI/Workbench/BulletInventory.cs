using System.Collections.Generic;
using UnityEngine;

public class BulletInventory : MonoBehaviour
{
    [SerializeField] private BulletInventorySlot slotPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private PlayerManager playerManager;
    
    private readonly List<BulletInventorySlot> _slots = new List<BulletInventorySlot>();
    
    private BattlePile pile;
    
    public void Init()
    {
        if (pile != null)
        {
            pile.OnPlayerBulletChanged -= UpdateInventory;
        }

        pile = playerManager.Player.Pile;
        pile.OnPlayerBulletChanged += UpdateInventory;
        UpdateInventory();
    }
    
    private void OnDestroy()
    {
        if (pile != null)
        {
            pile.OnPlayerBulletChanged -= UpdateInventory;
        }
    }
    
    private void UpdateInventory()
    {
        foreach (var slot in _slots)
        {
            Destroy(slot.gameObject);
        }
        
        _slots.Clear();
        
        foreach (var bullet in pile.PlayerPile)
        {
            BulletInventorySlot slot = Instantiate(slotPrefab, content);
            
            slot.Setup(bullet);
            
            _slots.Add(slot);
            
            slot.gameObject.SetActive(true);
        }
    }
}
