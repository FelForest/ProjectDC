using UnityEngine;

[System.Serializable]
public abstract class Item
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    
    public Sprite Image { get; private set; }
    
    public Item(ItemData data)
    {
        Name = data.Name;
        Description = data.Description;
        Image = data.Image;
    }
}
