namespace Develop05;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private readonly int _target;
    private readonly int _bonus;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int target,
        int bonus,
        int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _amountCompleted++;
        return _amountCompleted == _target ? Points + _bonus : Points;
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override string GetDetailsString() =>
        $"{(IsComplete() ? "[X]" : "[ ]")} {Name} ({Description}) -- " +
        $"Completed {_amountCompleted}/{_target} times";

    public override string GetStringRepresentation() =>
        $"Checklist|{Clean(Name)}|{Clean(Description)}|{Points}|{_target}|{_bonus}|{_amountCompleted}";
}
