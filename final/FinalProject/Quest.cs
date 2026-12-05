namespace DungeonAdventure;

public class Quest
{
    private bool _isCompleted;
    private string _title;
    private string _objective;

    public Quest(string title, string objective)
    {
        _title = title;
        _objective = objective;
        _isCompleted = false;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetObjective()
    {
        return _objective;
    }

    public void StartQuest()
    {
        // Placeholder for future quest-start logic.
    }

    public void CompleteQuest()
    {
        _isCompleted = true;
    }

    public string GetProgress()
    {
        return _isCompleted ? "Complete" : "In progress";
    }
}
