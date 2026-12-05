namespace DungeonAdventure;

public class Weapon : Item
{
    private int _damageBonus;

    public Weapon(string name, int damageBonus)
        : base(name, "A weapon that increases attack power.")
    {
        _damageBonus = damageBonus;
    }

    public override void Use(Player player)
    {
        Console.WriteLine($"You equip the {GetName()}.");
        // Placeholder for player attack power increase
    }
}
