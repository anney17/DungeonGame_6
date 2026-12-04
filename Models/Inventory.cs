using System;
using System.Collections.Generic;
using System.Text;

namespace DungeonGame.Models;

public class Inventory
{
    private List<Item> items = new List<Item>();

    private Dictionary<string, int> consumables = new Dictionary<string, int>();

    public void AddConsumable(string name, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        if (consumables.ContainsKey(name))
        {
            consumables[name] += amount;
        }
        else
        {
            consumables[name] = amount;
        }
    }

    public int GetConsumableCount(string name)
    {
        if (consumables.ContainsKey(name))
        {
            return consumables[name];
        }
        return 0;
    }

    // Тратит один расходник. false — если его нет
    public bool UseConsumable(string name)
    {
        int count = GetConsumableCount(name);
        if (count == 0)
        {
            return false;
        }

        if (count == 1)
        {
            consumables.Remove(name);
        }
        else
        {
            consumables[name] = count - 1;
        }
        return true;
    }

    public Dictionary<string, int> GetConsumables()
    {
        return new Dictionary<string, int>(consumables);
    }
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
