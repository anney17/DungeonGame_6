using System;
using System.Collections.Generic;
using System.Text;

using DungeonGame.Models;

namespace DungeonGame.Gameplay;

public static class ItemGenerator
{
    public static Item CreateRandom(Random random)
    {
        List<Item> pool = new List<Item>
        {
            new Item("Железный меч", ItemType.Weapon, 5, 20),
            new Item("Боевой топор", ItemType.Weapon, 8, 15),
            new Item("Кожаная броня", ItemType.Armor, 3, 10),
            new Item("Кольчуга", ItemType.Armor, 6, 20, ItemRarity.Rare)
        };

        int index = random.Next(pool.Count);
        return pool[index];
    }
}