namespace DungeonAdventure;

public class Boss : Enemy
{
    private string _specialAbility;

    public Boss(string name, int health, int attackPower)
        : base(name, health, attackPower, 20)
    {
        _specialAbility = "Power Slam";
    }

    public override void Attack(Character target)
    {
        Console.WriteLine($"The boss uses {_specialAbility} against {target.GetName()}.");
        target.TakeDamage(_attackPower);
    }

    public void UseSpecialAbility(Character target)
    {
        // Placeholder for a stronger boss attack.
    }
}
