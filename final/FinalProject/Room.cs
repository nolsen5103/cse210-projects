namespace DungeonAdventure;

public class Room
{
    private Dictionary<string, Room> _exits;
    private List<Enemy> _enemies;
    private List<Item> _items;
    private Quest _quest;

    private string _name;
    private string _description;

    public Room(string name, string description)
    {
        _name = name;
        _description = description;
        _exits = new Dictionary<string, Room>();
        _enemies = new List<Enemy>();
        _items = new List<Item>();
    }

    public void DisplayRoom()
    {
        Console.WriteLine($"\n--- {_name} ---");
        Console.WriteLine(_description);

        if (_enemies.Count > 0)
        {
            Console.Write("Enemies: ");
            for (int index = 0; index < _enemies.Count; index++)
            {
                Console.Write(_enemies[index].GetName());

                if (index < _enemies.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
        }

        if (_items.Count > 0)
        {
            Console.Write("Items: ");
            for (int index = 0; index < _items.Count; index++)
            {
                Console.Write(_items[index].GetName());

                if (index < _items.Count - 1)
                {
                    Console.Write(", ");
                }
            }

            Console.WriteLine();
        }

        Console.Write("Exits: ");
        int exitNumber = 0;
        foreach (string direction in _exits.Keys)
        {
            Console.Write(direction);

            if (exitNumber < _exits.Count - 1)
            {
                Console.Write(", ");
            }

            exitNumber++;
        }

        Console.WriteLine();
    }

    public void AddExit(string direction, Room room)
    {
        _exits[direction] = room;
    }

    public Room GetNextRoom(string direction)
    {
        return _exits.ContainsKey(direction) ? _exits[direction] : null;
    }

    public void AddEnemy(Enemy enemy)
    {
        _enemies.Add(enemy);
    }

    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public Enemy GetFirstLivingEnemy()
    {
        for (int index = 0; index < _enemies.Count; index++)
        {
            if (_enemies[index].IsAlive())
            {
                return _enemies[index];
            }
        }

        return null;
    }

    public bool IsCleared()
    {
        return GetFirstLivingEnemy() == null;
    }

    public void SetQuest(Quest quest)
    {
        _quest = quest;
    }
}
