using System;
using System.Collections.Generic;
using System.Text;

namespace DungeonGame.Models;

public class Item
{
    public string Name { get; }
    public ItemType Type { get; }
    public int Power { get; }      // бонус к атаке или броне
    public int Price { get; }

    public Item(string name, ItemType type, int power, int price)
    {
        Name = name;
        Type = type;
        Power = power;
        Price = price;
    }
}