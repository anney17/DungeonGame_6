using DungeonGame.Models;

namespace DungeonGame.Gameplay;

public static class EnemyGenerator
{
    public static Enemy CreateRandom(Random random, double difficulty)
    {
        Enemy enemy;
        int type = random.Next(1, 5);
        if (type == 1)
        {
            enemy = new Enemy("Гоблин", 40, 8, 2, 20, 5);
        }
        else if (type == 2)
        {
            enemy = new Enemy("Орк", 70, 12, 4, 35, 10);
        }
        else if (type == 3)
        {
            enemy = new Enemy("Скелет", 100, 16, 6, 50, 15);
            enemy.AddImmunity(EffectType.Poison);
        }
        else
        {
            enemy = new Enemy("Огненный дух", 60, 14, 0, 45, 12);
            enemy.AddImmunity(EffectType.Fire);
        }
        enemy.ApplyDifficulty(difficulty);
        return enemy;
    }

    public static Enemy CreateStrong(Random random, double difficulty)
    {
        Enemy enemy = CreateRandom(random, difficulty * 1.5);
        enemy.MakeStrong();
        return enemy;
    }

    public static BossEnemy CreateBoss(double difficulty)
    {
        Item trophy = new Item("Демонический клинок - Вразумитель", ItemType.Weapon, 10, 100, ItemRarity.Epic);
        BossEnemy boss = new BossEnemy("Хранитель Тьмы", 150, 20, 8, 200, 100, trophy);
        boss.ApplyDifficulty(difficulty);
        return boss;
    }
}