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
            new Item("Железный меч", ItemType.Weapon, 5, 40),
            new Item("Боевой топор", ItemType.Weapon, 8, 70),
            new Item("Кожаная броня", ItemType.Armor, 3, 35),
            new Item("Кольчуга", ItemType.Armor, 6, 65)
        };

        int index = random.Next(pool.Count);
        return pool[index];
    }
}