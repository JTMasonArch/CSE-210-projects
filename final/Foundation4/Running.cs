
class Running
{
    private double _distance;

    public Running(double distance)
    {
        _distance = distance;
    }

    public override string GetSummary()
    {
        return $"{_date.ToShortDateString()} Running ({_duration} min) - Distance: {_distance} km, Speed: {_speed} kph, Pace: {_pace} min per km";
    }
}