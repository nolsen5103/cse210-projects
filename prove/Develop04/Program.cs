using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathingActivity = new();
                    breathingActivity.Run();
                    break;

                case "2":
                    ReflectionActivity reflectionActivity = new();
                    reflectionActivity.Run();
                    break;

                case "3":
                    ListingActivity listingActivity = new();
                    listingActivity.Run();
                    break;

                case "4":
                    Console.WriteLine("Thank you for using the Mindfulness Program.");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
