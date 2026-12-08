using System.Collections.Generic;
namespace DungeonGame.Models;

public class GameStatistics
{
    public int RoomsPassed { get; private set; }
    public int EnemiesDefeated { get; private set; }
    public int PotionsUsed { get; private set; }
    public int DamageDealt { get; private set; }
    public int DamageTaken { get; private set; }

    public void RegisterRoom() => RoomsPassed++;
    public void RegisterPotion() => PotionsUsed++;
    public void RegisterDamageDealt(int amount) => DamageDealt += amount;
    public void RegisterDamageTaken(int amount) => DamageTaken += amount;

    private Dictionary<string, int> killsByKind = new Dictionary<string, int>();

    public void RegisterKill(Enemy enemy)
    {
        EnemiesDefeated++;

        if (killsByKind.ContainsKey(enemy.Kind))
        {
            killsByKind[enemy.Kind]++;
        }
        else
        {
            killsByKind[enemy.Kind] = 1;
        }
    }

    public Dictionary<string, int> GetKillsByKind()
    {
        return new Dictionary<string, int>(killsByKind);
    }
}