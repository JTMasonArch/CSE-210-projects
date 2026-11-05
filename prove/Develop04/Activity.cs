
class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;
    protected string _startMessage;
    protected string _endMessage;

    public Activity(int duration)
    {
        _duration = duration;
    }

    public void ActivityStart()
    {
        Console.Clear();
        Console.WriteLine($"\nWelcome to the {_name}.");
        Console.WriteLine("\n" + _description);
        Console.WriteLine("\nHow long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());

        Console.Clear();
        Console.WriteLine("Get ready...");
        PauseAnimation(3);
    }

    public void ActivityEnd()
    {
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        PauseAnimation(3);
        Console.Clear();
    }

    public void PauseAnimation(int seconds, List<string> animationFrames = null, int frameDelay = 500)
    {
        int animationCycles = seconds;
        if (animationFrames == null)
        {
            animationCycles = seconds * 2;
            animationFrames = new List<string> { "-", "\\", "|", "/" };
        }

        for (int i = 0; i < animationCycles; i++)
        {
            Console.Write(animationFrames[i % animationFrames.Count]);
            Thread.Sleep(frameDelay);
            Console.Write("\b \b");
        }
    }

}