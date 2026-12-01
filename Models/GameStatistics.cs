namespace DungeonGame.Models;

public class GameStatistics
{
    public int RoomsPassed { get; private set; }
    public int EnemiesDefeated { get; private set; }
    public int PotionsUsed { get; private set; }
    public int DamageDealt { get; private set; }
    public int DamageTaken { get; private set; }

    public void RegisterRoom() => RoomsPassed++;
    public void RegisterKill() => EnemiesDefeated++;
    public void RegisterPotion() => PotionsUsed++;
    public void RegisterDamageDealt(int amount) => DamageDealt += amount;
    public void RegisterDamageTaken(int amount) => DamageTaken += amount;
}