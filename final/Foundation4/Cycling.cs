
class Cycling
{
    private double _speed;

    public Cycling(double speed)
    {
        _speed = speed;
    }

    public override string GetSummary()
    {
        return $"{_date.ToShortDateString()} Cycling ({_duration} min) - Distance: {_distance} km, Speed: {_speed} kph, Pace: {_pace} min per km";
    }
}