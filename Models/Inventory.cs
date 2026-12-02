using System;
using System.Collections.Generic;
using System.Text;

namespace DungeonGame.Models;

public class Inventory
{
    private List<Item> items = new List<Item>();

    public int Capacity { get; }

    public Inventory(int capacity)
    {
        Capacity = capacity;
    }

    public int Count => items.Count;

    public bool IsFull => items.Count >= Capacity;

    // Возвращает false, если рюкзак полон
    public bool TryAdd(Item item)
    {
        if (IsFull)
        {
            return false;
        }
        items.Add(item);
        return true;
    }

    public bool Remove(Item item)
    {
        return items.Remove(item);
    }

    // Копия списка: снаружи можно читать, но нельзя испортить сам рюкзак
    public List<Item> GetItems()
    {
        return new List<Item>(items);
    }
}
