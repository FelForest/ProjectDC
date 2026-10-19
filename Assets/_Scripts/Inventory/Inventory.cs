using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    public List<Item> Items { get; private set; }

    public event Action OnItemAdded;

    public void AddItem(Item item)
    {
        if (item != null)
        {
            Items.Add(item);
            OnItemAdded?.Invoke();
        }
    }

    public Item GetItemByID(int index)
    {
        if (index >= 0 && index < Items.Count)
        {
            return Items[index];
        }
        return null;
    }

    public int Length()
    {
        return Items.Count;
    }

    public void RemoveItem(Item item)
    {
        Items.Remove(item);
    }
}
