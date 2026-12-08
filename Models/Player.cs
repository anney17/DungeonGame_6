using System;

namespace DungeonGame.Models;

public class Player
{
    private int gold;

    public string Name { get; }
    public HeroClass Class { get; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Attack { get; private set; }
    public int Defense { get; private set; }
    public int Mana { get; private set; }
    public int MaxMana { get; private set; }

    public int Gold
    {
        get { return gold; }
        private set
        {
            if (value < 0)
            {
                gold = 0;
            }
            else
            {
                gold = value;
            }
        }
    }

    public int Level { get; private set; }
    public int Experience { get; private set; }
    public bool IsDefending { get; private set; }

    // Поля для способностей
    public int AbilityCooldown { get; private set; }
    public int RageTurns { get; private set; }

    public bool IsAlive => Health > 0;

    public Item? Weapon { get; private set; }
    public Item? Armor { get; private set; }

    public int TotalDefense
    {
        get
        {
            int defense = Defense;
            if (Armor != null)
            {
                defense += Armor.Power;
            }
            return defense;
        }
    }

    public bool Equip(Item item)
    {
        if (!Inventory.Remove(item))
        {
            return false;
        }

        if (item.Type == ItemType.Weapon)
        {
            if (Weapon != null)
            {
                Inventory.TryAdd(Weapon);
            }
            Weapon = item;
        }
        else
        {
            if (Armor != null)
            {
                Inventory.TryAdd(Armor);
            }
            Armor = item;
        }

        return true;
    }
    public int TotalAttack
    {
        get
        {
            int attack = Attack;
            if (Weapon != null)
            {
                attack += Weapon.Power;
            }
            if (RageTurns > 0)
            {
                attack = attack * 3 / 2;
            }
            return attack;
        }
    }

  

    public Inventory Inventory { get; }
    public Player(string name, HeroClass heroClass,
                  int health, int attack, int defense,
                  int mana, int potions)
    {
        Name = name;
        Class = heroClass;

        if (health < 1)
        {
            health = 1;
        }

        Health = health;
        MaxHealth = health;
        Attack = attack;
        Defense = defense;
        Mana = mana;
        MaxMana = mana;
        Inventory = new Inventory(10);
        Inventory.AddConsumable(ConsumableNames.HealthPotion, potions);
        Gold = 0;
        Level = 1;
        Experience = 0;
        IsDefending = false;
        AbilityCooldown = 0;
        RageTurns = 0;
    }

    // === Базовые методы ===
    public void Defend()
    {
        IsDefending = true;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
    }

    // Удар врага: урон = атака - броня; при защите урон вдвое меньше,
    // после удара защита снимается; урон не меньше 1.
    public int TakeHit(int attackPower)
    {
        int damage = attackPower - TotalDefense;
        if (IsDefending)
        {
            damage /= 2;
            IsDefending = false;
        }
        if (damage < 1)
        {
            damage = 1;
        }
        TakeDamage(damage);
        return damage;
    }

    // Восстанавливает здоровье, но не выше MaxHealth.
    // Возвращает, сколько восстановлено.
    public int Heal(int amount)
    {
        int before = Health;
        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
        return Health - before;
    }

    // Если зелья есть и здоровье не максимальное — тратит зелье и лечит на 30.
    public bool UsePotion()
    {
        if (Health == MaxHealth)
        {
            return false;
        }
        if (!Inventory.UseConsumable(ConsumableNames.HealthPotion))
        {
            return false;
        }
        Heal(30);
        return true;
    }

    public void AddGold(int amount)
    {
        Gold += amount;
    }

    public bool TrySpendGold(int price)
    {
        if (Gold < price)
        {
            return false;
        }
        Gold -= price;
        return true;
    }

    // === Способности ===
    public bool CanUseAbility()
    {
        if (AbilityCooldown > 0)
        {
            return false;
        }
        if (Class == HeroClass.Mage && Mana < 20)
        {
            return false;
        }
        return true;
    }

    // Применяет способность класса. Возвращает урон, нанесённый врагу.
    public int UseAbility(Enemy enemy)
    {
        int damage = 0;
        switch (Class)
        {
            case HeroClass.Warrior:
                RageTurns = 3;
                AbilityCooldown = 5;
                damage = enemy.TakeHit(TotalAttack);
                break;

            case HeroClass.Mage:
                // Огненный шар: стихийный урон огнем = атака × 2 без учёта брони; стоит 20 маны
                Mana -= 20;
                AbilityCooldown = 3;
                damage = enemy.TakeElementalDamage(Attack * 2, EffectType.Fire);
                break;

            case HeroClass.Rogue:
                // Ядовитый клинок: обычный удар + яд (6 урона, 3 хода)
                AbilityCooldown = 4;
                damage = enemy.TakeHit(TotalAttack);
                enemy.ApplyPoison(6, 3);
                break;
        }
        return damage;
    }

    // Вызывается в конце каждого хода
    public void EndTurn()
    {
        if (AbilityCooldown > 0)
        {
            AbilityCooldown--;
        }
        if (RageTurns > 0)
        {
            RageTurns--;
        }
        // Маг восстанавливает 5 маны
        if (Class == HeroClass.Mage)
        {
            Mana += 5;
            if (Mana > MaxMana)
            {
                Mana = MaxMana;
            }
        }
    }

    // Вызывается в начале каждого боя
    public void ResetBattleState()
    {
        AbilityCooldown = 0;
        RageTurns = 0;
        IsDefending = false;
    }

    // === Опыт и уровни ===
    public bool AddExperience(int amount)
    {
        Experience += amount;
        int needed = Level * 100;
        if (Experience < needed)
        {
            return false;
        }
        Experience -= needed;
        LevelUp();
        return true;
    }

    private void LevelUp()
    {
        Level++;
        switch (Class)
        {
            case HeroClass.Warrior:
                MaxHealth += 20;
                Attack += 2;
                Defense += 1;
                break;
            case HeroClass.Mage:
                MaxHealth += 10;
                Attack += 3;
                MaxMana += 15;
                break;
            case HeroClass.Rogue:
                MaxHealth += 12;
                Attack += 3;
                break;
        }
        // Полное восстановление
        Health = MaxHealth;
        Mana = MaxMana;
    }
    public void AddAttack(int amount)
    {
        if (amount > 0)
        {
            Attack += amount;
        }
    }
}