public class GoalManager
{
    private const int PointsPerLevel = 1000;

    private static readonly string[] _ranks =
    {
        "Novice", "Apprentice", "Seeker", "Adventurer", "Champion", "Hero", "Legend"
    };

    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine()?.Trim() ?? "6";

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": ListGoalDetails(); break;
                case "3": SaveGoals(); break;
                case "4": LoadGoals(); break;
                case "5": RecordEvent(); break;
                case "6": break;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        int nextLevelAt = level * PointsPerLevel;
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {level} - {GetRank(level)} ({nextLevelAt - _score} points to the next level)");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit, loses points)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine()?.Trim();
        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ReadPositiveInt(type == "4"
            ? "How many points do you lose each time? "
            : "What is the amount of points associated with this goal? ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int index = ReadPositiveInt("Which goal did you accomplish? ") - 1;
        if (index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int levelBefore = GetLevel();
        int earned = _goals[index].RecordEvent();
        _score = Math.Max(0, _score + earned);

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else if (earned < 0)
        {
            Console.WriteLine($"You lost {-earned} points.");
        }
        Console.WriteLine($"You now have {_score} points.");

        int levelAfter = GetLevel();
        if (levelAfter > levelBefore)
        {
            Console.WriteLine($"*** LEVEL UP! You are now level {levelAfter}: {GetRank(levelAfter)}! ***");
        }
    }

    public void SaveGoals()
    {
        string fileName = ReadText("What is the filename for the goal file? ");
        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine($"Saved {_goals.Count} goal(s) to {fileName}.");
    }

    public void LoadGoals()
    {
        string fileName = ReadText("What is the filename for the goal file? ");
        if (!File.Exists(fileName))
        {
            Console.WriteLine($"File '{fileName}' not found.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);
        try
        {
            int score = int.Parse(lines[0]);
            List<Goal> goals = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() != "")
                {
                    goals.Add(CreateGoalFromLine(lines[i]));
                }
            }

            _score = score;
            _goals = goals;
            Console.WriteLine($"Loaded {_goals.Count} goal(s) from {fileName}.");
        }
        catch (Exception ex) when (ex is FormatException || ex is IndexOutOfRangeException)
        {
            Console.WriteLine($"Could not read '{fileName}': the file is not a valid goal file.");
        }
    }

    // Factory: builds the right Goal subclass from one saved line.
    private static Goal CreateGoalFromLine(string line)
    {
        string[] parts = line.Split('|');
        string name = parts[1];
        string description = parts[2];
        int points = int.Parse(parts[3]);

        switch (parts[0])
        {
            case "SimpleGoal":
                return new SimpleGoal(name, description, points, bool.Parse(parts[4]));
            case "EternalGoal":
                return new EternalGoal(name, description, points);
            case "ChecklistGoal":
                return new ChecklistGoal(name, description, points,
                    int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6]));
            case "NegativeGoal":
                return new NegativeGoal(name, description, points);
            default:
                throw new FormatException($"Unknown goal type: {parts[0]}");
        }
    }

    private int GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private static string GetRank(int level)
    {
        return _ranks[Math.Min(level, _ranks.Length) - 1];
    }

    // '|' is the save-file separator, so it is not allowed in names or descriptions.
    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Console.ReadLine()?.Trim() ?? "";
            if (text == "")
            {
                Console.WriteLine("Please type something.");
            }
            else if (text.Contains('|'))
            {
                Console.WriteLine("The character '|' is not allowed.");
            }
            else
            {
                return text;
            }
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
            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }
}
