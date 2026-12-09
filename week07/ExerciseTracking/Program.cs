using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running run = new Running("04 Dec 2026", 30, 4.8);
        Cycling bike = new Cycling("06 Dec 2026", 45, 20.0);
        Swimming swim = new Swimming("08 Dec 2026", 25, 30);

        activities.Add(run);
        activities.Add(bike);
        activities.Add(swim);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}