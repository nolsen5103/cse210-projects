namespace DungeonAdventure;

public class Potion : Item
{
    private int _healingAmount;

    public Potion(string name, int healingAmount)
        : base(name, "A potion that restores health.")
    {
        _healingAmount = healingAmount;
    }

    public override void Use(Player player)
    {
        player.Heal(_healingAmount);
        Console.WriteLine($"You drink the {GetName()} and restore {_healingAmount} health.");
    }
}
