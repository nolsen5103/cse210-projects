namespace DungeonAdventure;

public class Goblin : Enemy
{
    public Goblin(string name, int health, int attackPower)
        : base(name, health, attackPower, 5)
    {
    }

    public override void Attack(Character target)
    {
        Console.WriteLine($"The goblin quickly strikes {target.GetName()}.");
        target.TakeDamage(_attackPower);
    }
}
