using System.Collections.Generic;

namespace DungeonGame.Models;

public class Enemy
{
    public string Kind { get; }
    public string Name { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Attack { get; private set; }
    public int Defense { get; private set; }
    public int ExperienceReward { get; private set; }
    public int GoldReward { get; private set; }

    // Поля для яда
    public int PoisonTurns { get; private set; }
    public int PoisonDamage { get; private set; }

    public bool IsAlive => Health > 0;

    public Enemy(string name, int health, int attack,
                 int defense, int experienceReward, int goldReward)
    {
        Kind = name;
        Name = name;
        Health = health;
        MaxHealth = health;
        Attack = attack;
        Defense = defense;
        ExperienceReward = experienceReward;
        GoldReward = goldReward;
        PoisonTurns = 0;
        PoisonDamage = 0;
    }

    // Урон без учёта брони (ловушка, яд, магия) — закрыт для вызова снаружи
    private void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
    }

    // Удар оружием: броня уменьшает урон
    public int TakeHit(int attackPower)
    {
        int damage = attackPower - Defense;
        if (damage < 1)
        {
            damage = 1;
        }
        TakeDamage(damage);
        return damage;
    }

    // Усиливает/ослабляет врага под сложность
    public void ApplyDifficulty(double multiplier)
    {
        MaxHealth = (int)(MaxHealth * multiplier);
        Health = MaxHealth;
        Attack = (int)(Attack * multiplier);
    }

    // Делает врага сильным (правило находится внутри самого врага)
    public void MakeStrong()
    {
        Name = "Сильный " + Name;
        ExperienceReward *= 2;
        GoldReward *= 2;
    }

    // === Яд ===
    public bool ApplyPoison(int damagePerTurn, int turns)
    {
        if (IsImmuneTo(EffectType.Poison))
        {
            return false;
        }
        PoisonDamage = damagePerTurn;
        PoisonTurns = turns;
        return true;
    }

    // Урон ядом в начале хода врага.
    // Возвращает урон (0, если яда нет).
    public int ProcessPoison()
    {
        if (PoisonTurns <= 0)
        {
            return 0;
        }
        PoisonTurns--;
        TakeDamage(PoisonDamage);
        return PoisonDamage;
    }

    private HashSet<EffectType> immunities = new HashSet<EffectType>();

    public void AddImmunity(EffectType type)
    {
        immunities.Add(type);
    }

    public bool IsImmuneTo(EffectType type) => immunities.Contains(type);

    public HashSet<EffectType> GetImmunities()
    {
        return new HashSet<EffectType>(immunities);
    }

    // Урон стихией: броня не учитывается,
    // при иммунитете урона нет. Возвращает фактический урон.
    public int TakeElementalDamage(int damage, EffectType type)
    {
        if (IsImmuneTo(type))
        {
            return 0;
        }
        TakeDamage(damage);
        return damage;
    }
}