namespace DungeonAdventure;

public class Player : Character
{
    private int _experience;
    private int _level;
    private Inventory _inventory;

    public Player(string name, int maxHealth, int attackPower)
        : base(name, maxHealth, attackPower)
    {
        _experience = 0;
        _level = 1;
        _inventory = new Inventory();
    }

    public Inventory GetInventory()
    {
        return _inventory;
    }

    public override void Attack(Character target)
    {
        Console.WriteLine($"{GetName()} attacks {target.GetName()}.");
        target.TakeDamage(_attackPower);
    }

    public void Explore(Room room)
    {
        // Placeholder for future exploration events.
    }

    public void GainExperience(int amount)
    {
        _experience += amount;
        Console.WriteLine($"You gained {amount} experience.");

        if (_experience >= 10 * _level)
        {
            _level++;
            _attackPower++;
            Console.WriteLine($"You reached level {_level}!");
        }
    }

    public void UseItem(string itemName)
    {
        _inventory.UseItem(itemName, this);
    }

    public void CompleteQuest(Quest quest)
    {
        // Placeholder for future quest completion logic.
    }
}
