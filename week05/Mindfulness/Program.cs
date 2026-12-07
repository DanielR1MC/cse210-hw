using System;
using System.Collections.Generic;

//I added how many times each activity
// was completed and displaying a session summary when quitting. //

class Program
{
    static void Main(string[] args)
    {
        string choice = "";
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;
        List<string> completedLog = new List<string>();

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                breathingCount++;
                completedLog.Add($"Breathing Activity ({breathing.GetDuration()}s)");
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                reflectingCount++;
                completedLog.Add($"Reflecting Activity ({reflecting.GetDuration()}s)");
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                listingCount++;
                completedLog.Add($"Listing Activity ({listing.GetDuration()}s)");
            }
            else if (choice == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Session Summary:");
                Console.WriteLine($"  Breathing completed: {breathingCount}");
                Console.WriteLine($"  Reflecting completed: {reflectingCount}");
                Console.WriteLine($"  Listing completed: {listingCount}");
                Console.WriteLine();

                if (completedLog.Count > 0)
                {
                    Console.WriteLine("Activities done this session:");
                    foreach (string entry in completedLog)
                    {
                        Console.WriteLine($"  - {entry}");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("Goodbye!");
            }
        }
    }
}