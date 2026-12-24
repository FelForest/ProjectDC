using UnityEngine;

[System.Serializable]
public abstract class Item
{
    public uint DataId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    
    public Sprite Image { get; private set; }
    
    public Item(ItemData data)
    {
        DataId = data.Id;
        Name = data.Name;
        Description = data.Description;
        Image = data.Image;
    }
}
