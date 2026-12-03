
abstract class Activity
{
    
    protected DateTime _date;
    protected int _duration;
    protected int _speed;
    protected int _pace;

    public Activity(DateTime date, int duration)
    {
        _date = date;
        _duration = duration;
    }

    public abstract string GetSummary(){}

    protected virtual void CalculateDistance(int laps)
    {
        _distance = laps * 50 / 1000;
    }

    protected virtual void CalculateSpeed()
    {
        _speed = (_distance / _duration) * 60;
    }

    protected virtual void CalculatePace()
    {
        _pace = 60 / _speed;
    }

}