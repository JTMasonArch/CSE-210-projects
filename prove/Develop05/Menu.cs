

class Menu
{
    private List<string> _options;

    public Menu(List<string> options)
    {
        _options = options;
    }

    public string DisplayAndRun()
    {
        Console.WriteLine("Menu Options:");
        for (int i = 0; i < _options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_options[i]}");
        }

        Console.Write("Choose an option: ");
        string choice = Console.ReadLine();
        return choice;
    }
}