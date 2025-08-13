class ChecklistGoal : Goal
{
    private int TargetCount;
    private int CompletedCount;
    private int Bonus;

    public ChecklistGoal(string name, string description, int points, int targetCount, int bonus)
        : base(name, description, points)
    {
        TargetCount = targetCount;
        Bonus = bonus;
        CompletedCount = 0;
    }

    public override int RecordEvent()
    {
        if (CompletedCount < TargetCount)
        {
            CompletedCount++;
            if (CompletedCount == TargetCount)
                return Points + Bonus;
            return Points;
        }
        return 0;
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{Name}|{Description}|{Points}|{TargetCount}|{CompletedCount}|{Bonus}";
    }

    public override string GetDetailsString()
    {
        return $"[{CompletedCount}/{TargetCount}] {Name} ({Description})";
    }

    public static ChecklistGoal FromString(string str)
    {
        var parts = str.Split('|');
        var goal = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[6]));
        goal.CompletedCount = int.Parse(parts[5]);
        return goal;
    }
}
