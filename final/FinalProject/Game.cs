namespace DungeonAdventure;

public class Game
{
    private Player _player;
    private List<Room> _rooms;
    private Room _currentRoom;
    private bool _isRunning;

    public Game()
    {
        BuildWorld();
    }

    public void Start()
    {
        Console.WriteLine("=== THE LOST DUNGEON ===");
        Console.WriteLine("Find the treasure room and survive the dungeon.");
        Console.WriteLine("Type 'help' to see the available commands.\n");

        _isRunning = true;
        RunGameLoop();
    }

    public void RunGameLoop()
    {
        while (_isRunning && _player.IsAlive())
        {
            _currentRoom.DisplayRoom();
            Console.Write("\nCommand: ");
            string command = Console.ReadLine()?.Trim().ToLower() ?? "";
            ProcessCommand(command);
        }
    }

    public void ProcessCommand(string command)
    {
        switch (command)
        {
            case "north":
            case "n":
                Move("north");
                break;
            case "south":
            case "s":
                Move("south");
                break;
            case "east":
            case "e":
                Move("east");
                break;
            case "west":
            case "w":
                Move("west");
                break;
            case "look":
                _currentRoom.DisplayRoom();
                break;
            case "inventory":
            case "i":
            _player.GetInventory().DisplayItems();
                break;
            case "fight":
                Fight();
                break;
            case "help":
                DisplayHelp();
                break;
            case "quit":
            case "q":
                _isRunning = false;
                Console.WriteLine("You leave the dungeon for now.");
                break;
            default:
                Console.WriteLine("I do not understand that command.");
                break;
        }
    }

    public void CheckGameStatus()
    {
        // Placeholder for future victory and defeat rules.
    }

    private void Move(string direction)
    {
        Room nextRoom = _currentRoom.GetNextRoom(direction);

        if (nextRoom == null)
        {
            Console.WriteLine("You cannot go that way.");
            return;
        }

        _currentRoom = nextRoom;
        Console.WriteLine($"You travel {direction}.");
    }

    private void Fight()
    {
        Enemy enemy = _currentRoom.GetFirstLivingEnemy();

        if (enemy == null)
        {
            Console.WriteLine("There are no enemies to fight here.");
            return;
        }

        Console.WriteLine($"You fight the {enemy.GetName()}!");
        _player.Attack(enemy);

        if (enemy.IsAlive())
        {
            enemy.Attack(_player);
        }
        else
        {
            Console.WriteLine($"The {enemy.GetName()} was defeated.");
            _player.GainExperience(enemy.GetExperienceReward());
        }
    }

    private void DisplayHelp()
    {
        Console.WriteLine("Commands: north/n, south/s, east/e, west/w, look, fight, inventory/i, quit/q");
    }

    private void BuildWorld()
    {
        _player = new Player("Adventurer", 30, 8);
        _rooms = new List<Room>();

        Room entrance = new Room("Dungeon Entrance", "A cold stone entrance covered in old markings.");
        Room armory = new Room("Forgotten Armory", "Broken weapons and shields line the walls.");
        Room library = new Room("Ancient Library", "Dusty books describe a powerful treasure.");
        Room treasureRoom = new Room("Treasure Room", "A locked chest glitters in the torchlight.");

        entrance.AddExit("east", armory);
        armory.AddExit("west", entrance);
        armory.AddExit("north", library);
        library.AddExit("south", armory);
        library.AddExit("east", treasureRoom);
        treasureRoom.AddExit("west", library);

        armory.AddEnemy(new Goblin("Goblin Scout", 10, 3));
        library.AddEnemy(new Skeleton("Ancient Skeleton", 14, 4));
        treasureRoom.AddEnemy(new Boss("Dungeon Guardian", 24, 6));

        entrance.AddItem(new Potion("Small Healing Potion", 10));
        armory.AddItem(new Weapon("Rusty Sword", 3));
        library.AddItem(new Potion("Large Healing Potion", 15));

        _rooms.Add(entrance);
        _rooms.Add(armory);
        _rooms.Add(library);
        _rooms.Add(treasureRoom);
        _currentRoom = entrance;
    }
}
