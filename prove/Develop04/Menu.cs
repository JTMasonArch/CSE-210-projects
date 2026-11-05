
class Menu
{
    private List<string> _options = new List<string>();
    private string _action;

    public Menu(List<string> options)
    {
        _options = options;
        _options.Add("Quit");
    }
    
    public string DisplayAndRun()
    {
        Console.WriteLine("Menu Options:");
        for (int i = 0; i < _options.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_options[i]}");
        }
        Console.Write("Select a choice from the menu: ");
        _action = Console.ReadLine();
        return _action;
    }

}