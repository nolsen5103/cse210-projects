namespace DungeonAdventure;

public class Skeleton : Enemy
{
    public Skeleton(string name, int health, int attackPower)
        : base(name, health, attackPower, 7)
    {
    }

    public override void Attack(Character target)
    {
        Console.WriteLine($"The skeleton swings an old sword at {target.GetName()}.");
        target.TakeDamage(_attackPower);
    }
}
