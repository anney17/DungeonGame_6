using System;
using DungeonGame.Models;
using DungeonGame.Gameplay;
using DungeonGame.UI;

namespace DungeonGame;

class Program
{
    static void Main()
    {
        Random random = new Random();

        ConsoleUI.ShowTitle();

        Player player = CreateCharacter();
        double difficulty = ConsoleUI.ChooseDifficulty();
        GameStatistics stats = new GameStatistics();
        Bestiary bestiary = new Bestiary(5);

        RunDungeon(player, stats, bestiary, difficulty, random);

        ConsoleUI.ShowStatistics(stats);
        Console.WriteLine($"Бестиарий: {bestiary.SeenCount} из {bestiary.TotalKinds}");
        ConsoleUI.FinishGame(player);

        
    }

    // === Создание персонажа ===
    static Player CreateCharacter()
    {
        Console.Write("Введите имя персонажа: ");
        string name = Console.ReadLine() ?? "Безымянный герой";
        HeroClass heroClass = ConsoleUI.ChooseHeroClass();

        Player player;
        switch (heroClass)
        {
            case HeroClass.Warrior:
                player = new Player(name, heroClass, 120, 18, 10, 0, 3);
                Item starterSword = new Item("Старый меч", ItemType.Weapon, 2, 10);
                player.Inventory.TryAdd(starterSword);
                player.Equip(starterSword);
                break;
            case HeroClass.Mage:
                player = new Player(name, heroClass, 80, 25, 4, 60, 5);
                Item starterStaff = new Item("Ученический посох", ItemType.Weapon, 2, 10);
                player.Inventory.TryAdd(starterStaff);
                player.Equip(starterStaff);
                break;
            default:
                player = new Player(name, heroClass, 100, 21, 6, 0, 3);
                Item starterDagger = new Item("Ржавый кинжал", ItemType.Weapon, 2, 10);
                player.Inventory.TryAdd(starterDagger);
                player.Equip(starterDagger);
                break;
        }

        ConsoleUI.ShowPlayer(player);
        return player;
    }


    // === Прохождение подземелья ===
    static void RunDungeon(Player player, GameStatistics stats,
                           Bestiary bestiary, double difficulty, Random random)
    {
        for (int room = 1; room <=5; room++)
        {
            if (!player.IsAlive) return;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine($"КОМНАТА {room} ИЗ 5");
                Console.WriteLine("========================================");
                Console.WriteLine("1 — Идти дальше");
                Console.WriteLine("2 — Открыть инвентарь");
                Console.WriteLine("3 — Покинуть подземелье");
                int choice = ConsoleUI.ReadChoice(1, 3);

                if (choice == 2)
                {
                    ConsoleUI.ShowInventory(player);
                    List<Item> items = player.Inventory.GetItems();
                    if (items.Count > 0)
                    {
                        Console.WriteLine($"Введите номер предмета чтобы надеть (0 — назад):");
                        int itemChoice = ConsoleUI.ReadChoice(0, items.Count);
                        if (itemChoice > 0)
                        {
                            Item selected = items[itemChoice - 1];
                            if (player.Equip(selected))
                            {
                                Console.WriteLine($"Вы надели: {selected.Name}!");
                            }
                        }
                    }
                    continue;
                }

                if (choice == 3)
                {
                    Console.WriteLine("Вы покинули подземелье.");
                    return;
                }

                break;
            }

            stats.RegisterRoom();
            RoomType roomType = GenerateRoom(random);
            Console.WriteLine("Вы открываете дверь...");

            ProcessRoom(roomType, player, stats, bestiary, difficulty, random);
            if (!player.IsAlive) return;
        }
       
        // Финальный босс
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("             ФИНАЛЬНЫЙ БОСС");
        Console.WriteLine("========================================");
        Console.WriteLine("В глубине подземелья появляется Хранитель Тьмы!");

        BossEnemy boss = EnemyGenerator.CreateBoss(difficulty);
        ConsoleUI.ShowBossTrophy(boss.Trophy);
        bool won = StartBattle(player, boss, stats, bestiary, random);

        if (won)
        {
            Item trophy = boss.Trophy;
            bool added = player.Inventory.TryAdd(trophy);
            ConsoleUI.ShowTrophyResult(trophy, added);
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("                ПОБЕДА!");
            Console.WriteLine("========================================");
            Console.WriteLine("Вы победили Хранителя Тьмы и выбрались из подземелья.");
        }
    }

    // === Генерация комнат ===
    static RoomType GenerateRoom(Random random)
    {
        int r = random.Next(1, 101);
        if (r <= 20) return RoomType.Empty;
        if (r <= 45) return RoomType.Enemy;
        if (r <= 60) return RoomType.StrongEnemy;
        if (r <= 75) return RoomType.Trap;
        if (r <= 87) return RoomType.Treasure;
        if (r <= 95) return RoomType.Rest;
        return RoomType.Merchant;
    }

    // === Обработка комнаты ===
    static void ProcessRoom(RoomType roomType, Player player,
                            GameStatistics stats, Bestiary bestiary,
                            double difficulty, Random random)
    {
        switch (roomType)
        {
            case RoomType.Empty:
                Console.WriteLine("Комната пуста. Можно идти дальше.");
                break;

            case RoomType.Enemy:
                {
                    Enemy enemy = EnemyGenerator.CreateRandom(random, difficulty);
                    StartBattle(player, enemy, stats, bestiary, random);
                    break;
                }

            case RoomType.StrongEnemy:
                {
                    Enemy enemy = EnemyGenerator.CreateStrong(random, difficulty);
                    Console.WriteLine("Это сильный противник!");
                    StartBattle(player, enemy, stats, bestiary, random);
                    break;
                }

            case RoomType.Trap:
                ProcessTrap(player, stats);
                break;

            case RoomType.Treasure:
                ProcessTreasure(player);
                break;

            case RoomType.Rest:
                ProcessRest(player);
                break;

            case RoomType.Merchant:
                ProcessMerchant(player, random);
                break;
        }
    }
    
    // === Ловушка ===
    static void ProcessTrap(Player player, GameStatistics stats)
    {
        Console.WriteLine("Вы попали в ловушку!");
        int trapDamage = 15;
        stats.RegisterDamageTaken(trapDamage);
        player.TakeDamage(trapDamage);
        Console.WriteLine($"Получено {trapDamage} урона.");
        Console.WriteLine($"Ваше здоровье: {player.Health}/{player.MaxHealth}");
        if (!player.IsAlive)
        {
            Console.WriteLine("Ловушка оказалась смертельной!");
        }
    }

    // === Сокровище ===
    static void ProcessTreasure(Player player)
    {
        Random r = new Random();
        Console.WriteLine("Вы нашли сундук!");
        int reward = r.Next(1, 6);
        switch (reward)
        {
            case 1:
                player.Inventory.AddConsumable(ConsumableNames.HealthPotion, 1);
                Console.WriteLine($"Награда: {ConsumableNames.HealthPotion}! Всего зелий: {player.Inventory.GetConsumableCount(ConsumableNames.HealthPotion)}");
                break;
            case 2:
                player.Inventory.AddConsumable(ConsumableNames.Bomb, 1);
                Console.WriteLine($"Награда: {ConsumableNames.Bomb}! Всего бомб: {player.Inventory.GetConsumableCount(ConsumableNames.Bomb)}");
                break;
            case 3:
                player.AddAttack(2);
                Console.WriteLine($"Награда: древний свиток! Атака: {player.Attack}");
                break;
            case 4:
                player.AddAttack(4);
                Console.WriteLine($"Награда: древний артефакт! Атака: {player.Attack}");
                break;
            default:
                Item foundItem = ItemGenerator.CreateRandom(r);
                Console.WriteLine($"В сундуке лежит предмет: {foundItem.Name} (+{foundItem.Power})!");
                if (player.Inventory.TryAdd(foundItem))
                {
                    Console.WriteLine("Предмет добавлен в рюкзак.");
                }
                else
                {
                    Console.WriteLine("Рюкзак полон — предмет пришлось оставить.");
                }
                break;
        }
    }

    // === Отдых ===
    static void ProcessRest(Player player)
    {
        Console.WriteLine("Вы нашли безопасное место для отдыха.");
        int healed = player.Heal(20);
        Console.WriteLine($"Восстановлено {healed} здоровья. Здоровье: {player.Health}/{player.MaxHealth}");
    }

    // === Торговец ===
    static void ProcessMerchant(Player player, Random random)
    {
        Item itemForSale = ItemGenerator.CreateRandom(random);
        string bonusText = itemForSale.Type == ItemType.Weapon ? "Атака" : "Защита";

        Console.WriteLine("В комнате вас встречает торговец.");
        Console.WriteLine($"Ваше золото: {player.Gold}");

        Console.WriteLine("1 — Купить зелье лечения (10 золота)");
        Console.WriteLine("2 — Купить бомбу (15 золота)");
        Console.WriteLine("3 — Купить усиление атаки (15 золота)");
        Console.WriteLine($"4 — Купить предмет: {itemForSale.Name} ({bonusText} +{itemForSale.Power}, {itemForSale.Price} золота)");
        Console.WriteLine("5 — Уйти");

        int choice = ConsoleUI.ReadChoice(1, 5);
        switch (choice)
        {
            case 1:
                if (player.TrySpendGold(10))
                {
                    player.Inventory.AddConsumable(ConsumableNames.HealthPotion, 1);
                    Console.WriteLine($"Вы купили {ConsumableNames.HealthPotion}! Зелий: {player.Inventory.GetConsumableCount(ConsumableNames.HealthPotion)}");
                }
                else
                {
                    Console.WriteLine("Недостаточно золота.");
                }
                break;

            case 2:
                if (player.TrySpendGold(15))
                {
                    player.Inventory.AddConsumable(ConsumableNames.Bomb, 1);
                    Console.WriteLine($"Вы купили {ConsumableNames.Bomb}! Бомб: {player.Inventory.GetConsumableCount(ConsumableNames.Bomb)}");
                }
                else
                {
                    Console.WriteLine("Недостаточно золота.");
                }
                break;

            case 3:
                if (player.TrySpendGold(15))
                {
                    player.AddAttack(3);
                    Console.WriteLine($"Вы усилили атаку! Атака: {player.Attack}");
                }
                else
                {
                    Console.WriteLine("Недостаточно золота.");
                }
                break;

            case 4:
                if (player.Inventory.IsFull)
                {
                    Console.WriteLine("Рюкзак полон — некуда положить предмет.");
                    break;
                }

                if (player.TrySpendGold(itemForSale.Price))
                {
                    player.Inventory.TryAdd(itemForSale);
                    Console.WriteLine($"Вы купили «{itemForSale.Name}»! Предмет добавлен в рюкзак.");
                }
                else
                {
                    Console.WriteLine("Недостаточно золота.");
                }
                break;

            default:
                Console.WriteLine("Вы ушли от торговца.");
                break;
        }
    }

   
    // === Бой ===

    static bool StartBattle(Player player, Enemy enemy,
                            GameStatistics stats, Bestiary bestiary, Random random)
    {
        if (bestiary.Register(enemy))
        {
            Console.WriteLine("Новый враг! Запись добавлена в бестиарий");
        }

        ConsoleUI.ShowEnemy(enemy);
        player.ResetBattleState();
        bool fled = false;

        while (player.IsAlive && enemy.IsAlive && !fled)
        {
            fled = PlayerTurn(player, enemy, stats, random);

            if (enemy.IsAlive && !fled)
            {
                EnemyTurn(player, enemy, stats);
            }

            if (player.IsAlive && enemy.IsAlive && !fled)
            {
                player.EndTurn();
            }
        }

        if (enemy.IsAlive)
        {
            return false;
        }

        stats.RegisterKill(enemy);
        player.AddGold(enemy.GoldReward);
        bool levelUp = player.AddExperience(enemy.ExperienceReward);
        ConsoleUI.ShowReward(player, enemy, levelUp);
        return true;
    }

    // === Ход игрока ===
    static bool PlayerTurn(Player player, Enemy enemy,
                           GameStatistics stats, Random random)
    {
        ConsoleUI.ShowBattleStatus(player, enemy);
        ConsoleUI.ShowBattleMenu(player.Class, player.AbilityCooldown);
        int choice = ConsoleUI.ReadChoice(1, 6);

        if (choice == 1)
        {
            int power = player.TotalAttack;
            if (random.Next(100) < 20)
            {
                power *= 2;
                Console.WriteLine("КРИТИЧЕСКИЙ УДАР!");
            }
            int damage = enemy.TakeHit(power);
            stats.RegisterDamageDealt(damage);
            Console.WriteLine($"Вы наносите {damage} урона.");
        }
        else if (choice == 2)
        {
            if (player.UsePotion())
            {
                stats.RegisterPotion();
                Console.WriteLine($"Вы использовали зелье! Здоровье: {player.Health}/{player.MaxHealth}");
            }
            else
            {
                Console.WriteLine("Не удалось использовать зелье (нет зелий или здоровье максимальное).");
            }
        }
        else if (choice == 3)
        {
            player.Defend();
            Console.WriteLine("Вы заняли защитную позицию.");
        }
        else if (choice == 4)
        {
            Console.WriteLine("Вы сбежали из боя.");
            return true;
        }
        else if (choice == 5)
        {
            if (player.CanUseAbility())
            {
                int damage = player.UseAbility(enemy);
                stats.RegisterDamageDealt(damage);
                ConsoleUI.ShowAbilityUsed(player, damage);
            }
            else
            {
                Console.WriteLine("Способность пока недоступна.");
            }
        }
        else // 6 — Бросить бомбу
        {
            if (player.Inventory.UseConsumable(ConsumableNames.Bomb))
            {
                int damage = enemy.TakeElementalDamage(25, EffectType.Fire);
                stats.RegisterDamageDealt(damage);
                if (damage == 0)
                {
                    Console.WriteLine("Вы бросили бомбу, но враг невосприимчив к огню! Урон: 0.");
                }
                else
                {
                    Console.WriteLine($"Вы бросили бомбу! Нанесено {damage} урона огнём.");
                }
            }
            else
            {
                Console.WriteLine("У вас нет бомб!");
            }
        }

        return false;
    }

    // === Ход противника ===
    static void EnemyTurn(Player player, Enemy enemy, GameStatistics stats)
    {
        // Обработка яда в начале хода врага
        int poison = enemy.ProcessPoison();
        if (poison > 0)
        {
            stats.RegisterDamageDealt(poison);
            Console.WriteLine($"Яд: {enemy.Name} теряет {poison} HP.");
            if (!enemy.IsAlive)
            {
                return;
            }
        }

        int damage = player.TakeHit(enemy.Attack);
        stats.RegisterDamageTaken(damage);
        Console.WriteLine($"{enemy.Name} атакует: {damage} урона.");
        Console.WriteLine($"Ваше здоровье: {player.Health}/{player.MaxHealth}");

        if (!player.IsAlive)
        {
            Console.WriteLine("Ваш персонаж погиб!");
        }
    }
}