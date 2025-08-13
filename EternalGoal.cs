class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return Points;
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal|{Name}|{Description}|{Points}";
    }

    public override string GetDetailsString()
    {
        return $"[∞] {Name} ({Description})";
    }

    public static EternalGoal FromString(string str)
    {
        var parts = str.Split('|');
        return new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));
    }
}
