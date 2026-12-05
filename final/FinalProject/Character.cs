namespace DungeonAdventure;

public abstract class Character
{
    private int _health;
    private string _name;
    private int _maxHealth;
    protected int _attackPower;

    protected Character(string name, int maxHealth, int attackPower)
    {
        _name = name;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _attackPower = attackPower;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetHealth()
    {
        return _health;
    }

    public int GetMaxHealth()
    {
        return _maxHealth;
    }

    public abstract void Attack(Character target);

    public virtual void TakeDamage(int amount)
    {
        _health -= amount;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    public void Heal(int amount)
    {
        _health += amount;

        if (_health > _maxHealth)
        {
            _health = _maxHealth;
        }
    }

    public bool IsAlive()
    {
        return _health > 0;
    }

    public virtual string GetStatus()
    {
        return $"{_name}: {_health}/{_maxHealth} health";
    }
}
