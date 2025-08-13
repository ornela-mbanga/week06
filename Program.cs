using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    private static List<Goal> _goals = new List<Goal>();
    private static int _score = 0;
    private const string SaveFileName = "goals.txt";

    static void Main()
    {
        LoadGoals();

        while (true)
        {
            Console.Clear();
            DrawHeader();
            Console.WriteLine($"Current Score: {_score}");
            Console.WriteLine("1. Display Goals");
            Console.WriteLine("2. Create New Goal");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");
            Console.WriteLine("7. Delete a Goal (BONUS)");
            Console.Write("Choose an option (1-7): ");

            string choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1": DisplayGoals(); break;
                case "2": CreateGoal(); break;
                case "3": RecordEvent(); break;
                case "4": SaveGoals(); break;
                case "5": LoadGoals(); break;
                case "6":
                    SaveGoals();
                    Say("Goodbye!", ConsoleColor.Yellow);
                    return;
                case "7": DeleteGoal(); break;
                default:
                    Say("Invalid choice. Press Enter to continue...", ConsoleColor.Red);
                    Console.ReadLine();
                    break;
            }
        }
    }

    private static void DrawHeader()
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("===================================");
        Console.WriteLine("            ETERNAL QUEST");
        Console.WriteLine("===================================");
        Console.ForegroundColor = old;
    }

    private static void Say(string text, ConsoleColor color)
    {
        var old = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = old;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? "";
            if (int.TryParse(input, out int value))
                return value;
            Say("Please enter a valid integer.", ConsoleColor.Red);
        }
    }

    private static void DisplayGoals()
    {
        Console.Clear();
        DrawHeader();
        Console.WriteLine("=== Your Goals ===");
        if (_goals.Count == 0)
            Say("No goals found.", ConsoleColor.DarkYellow);
        else
        {
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }
        Console.WriteLine("\nPress Enter to return to menu...");
        Console.ReadLine();
    }

    private static void CreateGoal()
    {
        Console.Clear();
        DrawHeader();
        Console.WriteLine("=== Create New Goal ===");
        Console.WriteLine("Choose goal type:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        string choice = Console.ReadLine()?.Trim();

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Description: ");
        string description = Console.ReadLine();

        int points = ReadInt("Points per event: ");

        switch (choice)
        {
            case "1": _goals.Add(new SimpleGoal(name, description, points)); break;
            case "2": _goals.Add(new EternalGoal(name, description, points)); break;
            case "3":
                int targetCount = ReadInt("Number of times to complete: ");
                int bonusPoints = ReadInt("Bonus points on completion: ");
                _goals.Add(new ChecklistGoal(name, description, points, targetCount, bonusPoints));
                break;
            default:
                Say("Invalid goal type. Press Enter to return.", ConsoleColor.Red);
                Console.ReadLine();
                return;
        }

        Say("Goal created! Press Enter to return to menu...", ConsoleColor.Green);
        Console.ReadLine();
    }

    private static void RecordEvent()
    {
        Console.Clear();
        DrawHeader();
        Console.WriteLine("=== Record Event ===");
        if (_goals.Count == 0)
        {
            Say("No goals to record.", ConsoleColor.DarkYellow);
            Console.ReadLine();
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        int index = ReadInt("Select goal number to record event: ");
        if (index < 1 || index > _goals.Count)
            Say("Invalid selection.", ConsoleColor.Red);
        else
        {
            int pointsEarned = _goals[index - 1].RecordEvent();
            if (pointsEarned > 0)
            {
                _score += pointsEarned;
                Say($"Event recorded! You earned {pointsEarned} points.", ConsoleColor.Green);
            }
            else
                Say("This goal is already complete or cannot earn more points.", ConsoleColor.DarkYellow);
        }
        Console.WriteLine("Press Enter to return to menu...");
        Console.ReadLine();
    }

    private static void DeleteGoal()
    {
        Console.Clear();
        DrawHeader();
        Console.WriteLine("=== Delete a Goal (BONUS) ===");
        if (_goals.Count == 0)
        {
            Say("No goals to delete.", ConsoleColor.DarkYellow);
            Console.ReadLine();
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");

        int index = ReadInt("Select goal number to delete: ");
        if (index < 1 || index > _goals.Count)
            Say("Invalid selection.", ConsoleColor.Red);
        else
        {
            var removed = _goals[index - 1];
            _goals.RemoveAt(index - 1);
            Say($"Deleted: {removed.GetName()}", ConsoleColor.Yellow);
        }
        Console.WriteLine("Press Enter to return to menu...");
        Console.ReadLine();
    }

    private static void SaveGoals()
    {
        using StreamWriter writer = new StreamWriter(SaveFileName, false);
        writer.WriteLine(_score);
        foreach (var goal in _goals)
            writer.WriteLine(goal.GetStringRepresentation());

        Say("Goals saved!", ConsoleColor.Green);
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    private static void LoadGoals()
    {
        _goals.Clear();
        _score = 0;

        if (!File.Exists(SaveFileName)) return;

        string[] lines = File.ReadAllLines(SaveFileName);
        if (lines.Length == 0) return;

        int.TryParse(lines[0], out _score);

        _score = int.Parse(lines[0]);
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.StartsWith("SimpleGoal|")) _goals.Add(SimpleGoal.FromString(line));
            else if (line.StartsWith("EternalGoal|")) _goals.Add(EternalGoal.FromString(line));
            else if (line.StartsWith("ChecklistGoal|")) _goals.Add(ChecklistGoal.FromString(line));
        }

        Say("Goals loaded!", ConsoleColor.Green);
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}
