using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the ExerciseTracking Project.");
        Running running = new Running("7th Dec 2026", "Running", 20, 100, 9, 6);
        // Console.WriteLine(running.GetDistance());
        // Console.WriteLine(running.GetSpeed());
        // Console.WriteLine(running.GetPace());
        // running.GetSummary();

        Cycling cycling = new Cycling("5th Dec 2026", "Cycling", 40, 200, 40, 20);
        // cycling.GetSummary();

        Swimming swimming = new Swimming("4th Dec 2026", "Swimming", 60, 50, 8, 15, 10);
        // swimming.GetSummary();

        List<Activity> exerciseList = new List<Activity>();
        exerciseList.Add(running);
        exerciseList.Add(cycling);
        exerciseList.Add(swimming);

        foreach(Activity a in exerciseList)
        {
            a.GetSummary();
        }

    }
}