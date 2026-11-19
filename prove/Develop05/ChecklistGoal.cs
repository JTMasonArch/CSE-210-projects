
class ChecklistGoal : Goal
{
    private int _timesDone;
    private int _timesNeeded;
    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points, int timesNeeded, int bonusPoints, int timesDone = 0) : base(name, description, points)
    {
        _timesDone = 0;
        _timesNeeded = timesNeeded;
        _timesDone = timesDone;
        _bonusPoints = bonusPoints;
    }

    public override void RecordEvent()
    {
        _timesDone++;
        if (_timesDone >= _timesNeeded)
        {
            IsComplete();
            Console.WriteLine($"Congratulations! You have completed the checklist goal and earned {_points + _bonusPoints} points!");
        }
        else
        {
            Console.WriteLine($"You have completed {_timesDone}/{_timesNeeded} times. You have earned {_points} points!");
        }

        
    }

    public override string SaveFormat()
    {   
        return $"{GetType().Name}|{_name}|{_desc}|{_points}|{_isComplete}|{_timesDone}|{_timesNeeded}|{_bonusPoints}";
    }

}