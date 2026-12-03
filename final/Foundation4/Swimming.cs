
class Swimming
{
    private int _laps;

    public Swimming(int laps)
    {
        _laps = laps;
    }

    public override string GetSummary()
    {
        return $"{_date.ToShortDateString()} Swimming ({_duration} min) - Distance: {_distance} km, Speed: {_speed} kph, Pace: {_pace} min per km";
    }
}