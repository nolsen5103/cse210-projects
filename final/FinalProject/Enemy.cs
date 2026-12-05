namespace DungeonAdventure;

public abstract class Enemy : Character
{
    private int _experienceReward;

    protected Enemy(string name, int maxHealth, int attackPower, int experienceReward)
        : base(name, maxHealth, attackPower)
    {
        _experienceReward = experienceReward;
    }

    public int GetExperienceReward()
    {
        return _experienceReward;
    }

    public virtual Item DropReward()
    {
        return null;
    }
}
