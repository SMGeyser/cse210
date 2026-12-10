/*
I made it so that when you use the option to quit the program it will
automatically save your goals so that you don't have to remember to save them

Also made it so that the goals will automatically load on starting the program
*/
public class Program
{
    public static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.LoadGoals();
        bool finished = false;
        while (finished == false)
        {
            manager.DisplayPlayerInfo();
            Console.WriteLine("1. Create Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();
            if (choice == "1")
            {
                manager.CreateGoal();
            }
            else if (choice == "2")
            {
                manager.ListGoalDetails();
            }
            else if (choice == "3")
            {
                manager.RecordEvent();
            }
            else if (choice == "4")
            {
                manager.SaveGoals();
            }
            else if (choice == "5")
            {
                manager.LoadGoals();
            }
            else if (choice == "6")
            {
                manager.SaveGoals();
                finished = true;
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}
