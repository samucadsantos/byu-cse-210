using System;
using System.Collections.Generic;

// Exceeding the core requirements:
// 1. A fourth activity, the Grounding Activity (5-4-3-2-1 technique), derived from Activity
//    like the other three.
// 2. Prompts and questions never repeat until all of them have been used once in the
//    session (Activity.GetRandomUnused).
// 3. An activity log (ActivityLog) counts how many times each activity was done and the
//    total seconds spent. It is loaded from "mindfulness_log.txt" when the program starts,
//    saved after every activity, and can be viewed from the menu.
// 4. The breathing activity shows a bar that grows while breathing in and shrinks while
//    breathing out, moving fast at first and slowing down near the end of each breath.
// 5. The duration input is validated, so typing something that is not a positive whole
//    number asks again instead of crashing.

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();
        GroundingActivity grounding = new GroundingActivity();

        Dictionary<string, Activity> activities = new Dictionary<string, Activity>
        {
            { "1", breathing },
            { "2", reflecting },
            { "3", listing },
            { "4", grounding }
        };

        ActivityLog log = new ActivityLog("mindfulness_log.txt");
        log.Load();

        string choice = "";

        while (choice != "6")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start grounding activity");
            Console.WriteLine("  5. View activity log");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine() ?? "6";

            if (activities.ContainsKey(choice))
            {
                Activity activity = activities[choice];
                activity.Run();
                log.Record(activity);
                log.Save();
            }
            else if (choice == "5")
            {
                log.Display();
                Console.WriteLine();
                Console.WriteLine("Press enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }
}
