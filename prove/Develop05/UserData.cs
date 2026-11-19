

class UserData
{
    private int _totalPoints;
    private List<Goal> _goals;

    public UserData()
    {
        _totalPoints = 0;
        _goals = new List<Goal>();
    }

    public UserData(string FileName)
    {
        _totalPoints = 0;
        _goals = new List<Goal>();
        Load(FileName);
    }

    public void Save(string FileName)
    {
        using (StreamWriter writer = new StreamWriter(FileName))
        {
            writer.WriteLine(_totalPoints);
            foreach (Goal goal in _goals)
            {
                string saveFormat = goal.SaveFormat();
                if (goal is ChecklistGoal checklistGoal)
                {
                    writer.WriteLine(saveFormat);
                }
                else
                {
                    writer.WriteLine(saveFormat);
                }
            }
        }
    }

    public void Load(string FileName)
    {
        if (File.Exists(FileName) && new FileInfo(FileName).Length > 0)
        {
            string[] lines = File.ReadAllLines(FileName);
            _totalPoints = int.Parse(lines[0]);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                bool isComplete = bool.Parse(parts[4]);

                Goal goal;
                if (type == "SimpleGoal")
                {
                    goal = new SimpleGoal(name, description, points);
                }
                else if (type == "EternalGoal")
                {
                    goal = new EternalGoal(name, description, points);
                }
                else if (type == "ChecklistGoal")
                {
                    int timesDone = int.Parse(parts[5]);
                    int timesNeeded = int.Parse(parts[6]);
                    int bonusPoints = int.Parse(parts[7]);
                    goal = new ChecklistGoal(name, description, points, timesNeeded, timesDone, bonusPoints);
                }
                else
                {
                    throw new Exception("Unknown goal type");
                }

                if (isComplete)
                {
                    goal.IsComplete();
                }

                _goals.Add(goal);
            }
        }
    }

    public void DisplayGoals()
    {
        Console.WriteLine($"You have {_totalPoints} points.");
        foreach (Goal goal in _goals)
        {
            goal.Display();
        }
    }

    public void CreateGoal(string type, string name, string description, int points, int timesNeeded = 0, int bonusPoints = 0)
    {
        Goal goal = null;
        if (type == "Simple")
        {
            goal = new SimpleGoal(name, description, points);
        }
        else if (type == "Eternal")
        {
            goal = new EternalGoal(name, description, points);
        }
        else if (type == "Checklist")
        {
            goal = new ChecklistGoal(name, description, points, timesNeeded, bonusPoints);
        }

        _goals.Add(goal);
    }

    public void RecordEvent(string name)
    {
        foreach (Goal goal in _goals)
        {
            if (goal.GetName() == name)
            {
                goal.RecordEvent();
                break;
            }
        }
    }

}