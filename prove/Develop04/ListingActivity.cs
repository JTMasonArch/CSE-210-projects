
class ListingActivity : Activity
{
    int _number;
    List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    public ListingActivity() : base(0)
    {
        _name = "Listing Activity";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
    }

    public string SelectPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }

    public void StartListing()
    {
        ActivityStart();

        Console.WriteLine("List as many responses you can to the following prompt:\n");
        string prompt = SelectPrompt();
        Console.WriteLine($"--- {prompt} ---\n");
        Console.WriteLine("You may begin in: ");
        PauseAnimation(5, ["5", "4", "3", "2", "1"], 1000);

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            if (DateTime.Now >= endTime)
            {
                break;
            }
            string response = Console.ReadLine();
            _number++;
        }

        Console.WriteLine($"\nYou listed {_number} items!");
        Console.WriteLine("\nWell done!");
        PauseAnimation(3);

        ActivityEnd();
        
    }
}