namespace Develop05;

public static class Program
{
    private static readonly List<Goal> Goals = new();
    private static int _score;

    public static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine($"You have {_score} points.\n");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice: ");

            switch (Console.ReadLine())
            {
                case "1": CreateGoal(); break;
                case "2": ListGoals(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": running = false; break;
                default: Pause("Please choose a number from 1 to 6."); break;
            }
        }
    }

    private static void CreateGoal()
    {
        Console.WriteLine("\nThe types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine() ?? "";

        string name = ReadRequired("What is the name of your goal? ");
        string description = ReadRequired("What is a short description? ");
        int points = ReadPositiveInt("What is the amount of points associated with this goal? ");

        Goal? goal = null;
        switch (type)
        {
            case "1":
                goal = new SimpleGoal(name, description, points);
                break;
            case "2":
                goal = new EternalGoal(name, description, points);
                break;
            case "3":
                goal = CreateChecklistGoal(name, description, points);
                break;
        }

        if (goal is null)
        {
            Pause("That goal type is not valid.");
            return;
        }

        Goals.Add(goal);
        Pause("Goal created.");
    }

    private static Goal CreateChecklistGoal(string name, string description, int points)
    {
        int target = ReadPositiveInt("How many times does this goal need to be completed? ");
        int bonus = ReadPositiveInt("What is the bonus for completing it? ");
        return new ChecklistGoal(name, description, points, target, bonus);
    }

    private static void ListGoals()
    {
        Console.WriteLine("\nThe goals are:");

        if (Goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
        }
        else
        {
            for (int i = 0; i < Goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Goals[i].GetDetailsString()}");
            }
        }

        Pause();
    }

    private static void RecordEvent()
    {
        if (Goals.Count == 0)
        {
            Pause("You must create a goal before recording an event.");
            return;
        }

        ListGoalsWithoutPause();
        int choice = ReadPositiveInt("Which goal did you accomplish? ") - 1;

        if (choice < 0 || choice >= Goals.Count)
        {
            Pause("That goal number is not valid.");
            return;
        }

        int earned = Goals[choice].RecordEvent();
        _score += earned;
        Pause($"You earned {earned} points!");
    }

    private static void SaveGoals()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine() ?? "goals.txt";

        List<string> lines = new() { _score.ToString() };
        foreach (Goal goal in Goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }
        File.WriteAllLines(filename, lines);
        Pause("Goals saved.");
    }

    private static void LoadGoals()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine() ?? "goals.txt";

        if (!File.Exists(filename))
        {
            Pause("That file could not be found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0 || !int.TryParse(lines[0], out _score))
        {
            Pause("The file format is invalid.");
            return;
        }

        Goals.Clear();
        foreach (string line in lines.Skip(1))
        {
            Goal? goal = ParseGoal(line);
            if (goal is not null)
            {
                Goals.Add(goal);
            }
        }

        Pause("Goals loaded.");
    }

    private static Goal? ParseGoal(string line)
    {
        string[] parts = line.Split('|');
        try
        {
            switch (parts[0])
            {
                case "Simple":
                    return new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), bool.Parse(parts[4]));
                case "Eternal":
                    return new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
                case "Checklist":
                    return new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]),
                        int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]));
                default:
                    return null;
            }
        }
        catch (IndexOutOfRangeException)
        {
            return null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static void ListGoalsWithoutPause()
    {
        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < Goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Goals[i].GetDetailsString()}");
        }
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a positive whole number.");
        }
    }

    private static void Pause(string message = "")
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine(message);
        }

        Console.WriteLine("Press Enter to continue.");
        Console.ReadLine();
    }
}
