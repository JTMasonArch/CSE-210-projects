
class BreathingActivity : Activity
{
    
    public BreathingActivity() : base(0)
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void StartBreathing()
    {
        ActivityStart();

        BreathingCycle();
        Console.WriteLine("\nWell done!");
        PauseAnimation(3);

        ActivityEnd();
    }

    public void BreathingCycle()
    {
        int cycles = _duration / 10;
        for (int i = 0; i < cycles; i++)
        {
            Console.WriteLine("\nBreathe in...");
            PauseAnimation(4, ["4", "3", "2", "1"], 1000);
            Console.WriteLine("Breathe out...");
            PauseAnimation(6, ["6", "5", "4", "3", "2", "1"], 1000);
        }
    }
    
}