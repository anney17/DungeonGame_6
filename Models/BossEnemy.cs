using System;
using System.Collections.Generic;
using System.Text;

namespace DungeonGame.Models;

public class BossEnemy : Enemy
{
    public Item Trophy { get; }

    public BossEnemy(string name, int health, int attack,
                     int defense, int experienceReward, int goldReward,
                     Item trophy)
        : base(name, health, attack, defense, experienceReward, goldReward)
    {
        Trophy = trophy;
    }
}