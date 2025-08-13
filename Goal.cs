abstract class Goal
{
    protected string Name;
    protected string Description;
    protected int Points;

    public Goal(string name, string description, int points)
    {
        Name = name;
        Description = description;
        Points = points;
    }

    public abstract int RecordEvent();
    public abstract string GetStringRepresentation();
    public abstract string GetDetailsString();
    public string GetName() => Name;
}
