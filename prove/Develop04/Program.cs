using System;

class Program
{
    static void Main(string[] args)
    {
        List<string> menuOptions = new List<string>
        {
            "Start Breathing Activity",
            "Start Reflection Activity",
            "Start Listing Activity"
        };

        Menu mainMenu = new Menu(menuOptions);
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectionActivity reflectionActivity = new ReflectionActivity();
        ListingActivity listingActivity = new ListingActivity();

        while (true)
        {
            
            string action = mainMenu.DisplayAndRun();

            switch (action)
            {
                case "1":
                    breathingActivity.StartBreathing();
                    break;
                case "2":
                    reflectionActivity.StartReflection();
                    break;
                case "3":
                    listingActivity.StartListing();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

    }
}