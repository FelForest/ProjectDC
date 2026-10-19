using UnityEngine;

public class CartridgeCreator : Singleton<CartridgeCreator>
{
     [field : SerializeField] private CartridgeSlot CartridgePrefab {get; set;}
     
     public CartridgeSlot CreateCartridge(Transform parent)
     {
         CartridgeSlot cartridge = Instantiate<CartridgeSlot>(CartridgePrefab, parent);
         return cartridge;
     }
}
