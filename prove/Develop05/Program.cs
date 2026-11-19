using System;

class Program
{
    static void Main(string[] args)
    {
        
        Console.WriteLine("Welcome to the Goal Tracker!");
        bool active = true;

        string fileName = null;

        UserData userData = new UserData();
        Console.WriteLine("Would you like to load a file? (y/n)");
        string loadChoice = Console.ReadLine();
        if (loadChoice.ToLower() == "y")
        {
            Console.WriteLine("Enter the file name to load:");
            fileName = Console.ReadLine();
            userData.Load(fileName);
        }
        
        while (active)
        {
            List<string> options = new List<string>
            {
                "Create New Goal",
                "List Goals",
                "Save Goals",
                "Load Goals",
                "Record Event",
                "Quit"
            };
            Menu menu = new Menu(options);
            string choice = menu.DisplayAndRun();
            

            switch (choice)
            {
                case "1":
                    // Create New Goal
                    Console.WriteLine("Enter the type of goal (Simple, Eternal, Checklist):");
                    string goalType = Console.ReadLine();
                    Console.WriteLine("Enter the name of the goal:");
                    string goalName = Console.ReadLine();
                    Console.WriteLine("Enter the description of the goal:");
                    string goalDescription = Console.ReadLine();
                    Console.WriteLine("Enter the points for the goal:");
                    int goalPoints = int.Parse(Console.ReadLine());
                    if (goalType == "Checklist")
                    {
                        Console.WriteLine("Enter the number of times needed to complete the goal:");
                        int timesNeeded = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter the bonus points for completing the goal:");
                        int bonusPoints = int.Parse(Console.ReadLine());
                        userData.CreateGoal(goalType, goalName, goalDescription, goalPoints, timesNeeded, bonusPoints);
                    }
                    else
                    {
                        userData.CreateGoal(goalType, goalName, goalDescription, goalPoints);
                    }
                    break;
                case "2":
                    // List Goals
                    userData.DisplayGoals();
                    Console.ReadLine();
                    break;
                case "3":
                    // Save Goals
                    if (fileName == null)
                    {
                        Console.WriteLine("Enter the file name to save:");
                        fileName = Console.ReadLine();
                    }
                    userData.Save(fileName);
                    break;
                case "4":
                    // Load Goals
                    Console.WriteLine("Enter the file name to load:");
                    fileName = Console.ReadLine();
                    userData.Load(fileName);
                    break;
                case "5":
                    // Record Event
                    Console.WriteLine("Enter the name of the goal to record an event for:");
                    goalName = Console.ReadLine();
                    userData.RecordEvent(goalName);
                    break;
                case "6":
                    // Quit
                    active = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            Console.Clear();
        }
    }

}