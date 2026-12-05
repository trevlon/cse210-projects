/*

Note: I didn't get the loading goals to work

Note: When you record event and you see the title of the events you made, it will not be numbered, for example 1.pray, but it still works
      in the order you made them

*/

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}