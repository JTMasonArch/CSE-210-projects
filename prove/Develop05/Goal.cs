
abstract class  Goal
{
    protected string _name;
    protected string _desc;
    protected int _points;
    protected bool _isComplete;

    public Goal(string name, string desc, int points)
    {
        _name = name;
        _desc = desc;
        _points = points;
        _isComplete = false;
    }

    public void IsComplete()
    {
        _isComplete = true;
    }

    public void Display()
    {
        string status = _isComplete ? "[X]" : "[ ]";
        Console.WriteLine($"{status} {_name} ({_desc})");
    }

    public abstract void RecordEvent();

    public virtual string SaveFormat()
    {
        return $"{GetType().Name}|{_name}|{_desc}|{_points}|{_isComplete}";
    }

    public string GetName()
    {
        return _name;
    }
}