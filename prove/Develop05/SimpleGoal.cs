
class SimpleGoal : Goal
{
    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
    }

    public override void RecordEvent()
    {
        IsComplete();
        Console.WriteLine($"Congratulations! You have earned {_points} points!");
    }
}