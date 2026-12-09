using System;
using System.Media;
class Program
{
    static void Main(string[] args)
    {
        Breathing testBreathe = new Breathing();
        Listing testListing = new Listing();
        Reflection testReflection = new Reflection();

        Console.WriteLine("Welcome to the Mindfulness program!!");
        bool _finish = false;
        while (_finish == false)
        {
            Console.Write("-- Choose a mindfulness activity --\n1. Breathing Activity\n2. Listing Activity\n3. Reflection Activity\n4. Exit\n\nChoose a number: ");
            string choice = Console.ReadLine();
            if (int.TryParse(choice, out int _choice))
            {
                if (_choice == 1)
                {
                    testBreathe.PlayBreathing();
                }
                else if (_choice == 2)
                {
                    testListing.PlayListing();
                }
                else if (_choice == 3)
                {
                    testReflection.playReflection();
                }
                else if (_choice == 4)
                {
                    _finish = true;
                }
                else
                {
                    Console.WriteLine("Invalid Choice. Try again.");
                }
            }
            else
            {
                Console.WriteLine("Invalid: Please pick a number");
            }
        }
    }
}