class SimpleGoal : Goal
{
    private bool Completed;

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
        Completed = false;
    }

    public override int RecordEvent()
    {
        if (!Completed)
        {
            Completed = true;
            return Points;
        }
        return 0;
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal|{Name}|{Description}|{Points}|{Completed}";
    }

    public override string GetDetailsString()
    {
        string status = Completed ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description})";
    }

    public static SimpleGoal FromString(string str)
    {
        var parts = str.Split('|');
        var goal = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));
        goal.Completed = bool.Parse(parts[4]);
        return goal;
    }
}
