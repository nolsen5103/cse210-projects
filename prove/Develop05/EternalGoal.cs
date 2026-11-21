namespace Develop05;

public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent() => Points;

    public override bool IsComplete() => false;

    public override string GetDetailsString() =>
        $"[ ] {Name} ({Description})";

    public override string GetStringRepresentation() =>
        $"Eternal|{Clean(Name)}|{Clean(Description)}|{Points}";
}
