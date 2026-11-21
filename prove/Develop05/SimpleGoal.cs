namespace Develop05;

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return Points;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetDetailsString() =>
        $"{(IsComplete() ? "[X]" : "[ ]")} {Name} ({Description})";

    public override string GetStringRepresentation() =>
        $"Simple|{Clean(Name)}|{Clean(Description)}|{Points}|{_isComplete}";
}
