using System.Reflection.Metadata;
using System.Runtime.Serialization;
using System.IO;
using System.IO.Enumeration;

public class GoalManager
{
   private List<Goal> _goal = new List<Goal>();
   private int _score;

   public GoalManager()
    {
        _goal = new List<Goal>();
        _score = 0;
    }

   public void Start()
    {
        int quit = 0;
        while(quit !=6)
        {
          Console.WriteLine("");
          DisplayPlayerInfo();
          Console.WriteLine("");
          Console.WriteLine("Menu Options: \n1. Create New Goal \n2. List Goals \n3. Save Goals" +
          "\n4. Load Goals \n5. Record Event \n6. Quit");

          Console.Write("Select a choice from the menu: ");
          int userChoice = int.Parse(Console.ReadLine());

         if(userChoice == 6)
                {
                    break;
                }

         if(userChoice == 1 )
         {
            Console.WriteLine("The types of goals are: \n1. Simple Goal \n2. Eternal Goal \n3. Checklist Goal");
            CreateGoal();    
          }   

          if(userChoice == 2)
            {
                ListGoalDetails();
            } 
           
           if(userChoice == 3)
            {
                SaveGoals();
            }

            if(userChoice == 4)
            {
                LoadGoals();
            }

          if(userChoice == 5)
            {
                RecordEvent();
            }
    } 
}  
       

    public void DisplayPlayerInfo()
    {
      Console.WriteLine($"You have {_score} points");
    }

    public void ListGoalNames()
    {
       foreach(Goal goal in _goal)
        {
            Console.WriteLine(goal.GetNameString());
        }
    }

    public void ListGoalDetails()
    {
         foreach(Goal goal in _goal)
        {
            Console.WriteLine(goal.GetStringRepresentation());
        }
        
    }

    public void CreateGoal()
    {
        Console.Write("Which type of goal would you like to create ");
        int userChoice2 = int.Parse(Console.ReadLine());
        
          if(userChoice2 == 1)
            {
                Console.Write("What is the name of your goal? ");
                string goalName = Console.ReadLine();

                Console.Write("What is a short description of it? ");
                string goalDescription = Console.ReadLine();

                Console.Write("What is the amount of points associated with this goal? ");
                int goalPoints = int.Parse(Console.ReadLine());
               
                SimpleGoal simpleGoal = new SimpleGoal(goalName, goalDescription, goalPoints);

                // Add to list defined as a member variable above
                _goal.Add(simpleGoal);
            }

            else if(userChoice2 == 2)
            {
                 Console.Write("What is the name of your goal? ");
                string goalName = Console.ReadLine();

                Console.Write("What is a short description of it? ");
                string goalDescription = Console.ReadLine();

                Console.Write("What is the amount of points associated with this goal? ");
                int goalPoints = int.Parse(Console.ReadLine());

                EternalGoal eternalGoal = new EternalGoal(goalName, goalDescription, goalPoints);

                 // Add to list defined as a member variable above
                _goal.Add(eternalGoal);
            }

            else if(userChoice2 == 3)
            {
                Console.Write("What is the name of your goal? ");
                string goalName = Console.ReadLine();

                Console.Write("What is a short description of it? ");
                string goalDescription = Console.ReadLine();

                Console.Write("What is the amount of points associated with this goal? ");
                int goalPoints = int.Parse(Console.ReadLine());

                Console.Write("How many times does this goal needs to be accomplished for a bonus? ");
                int goalRange = int.Parse(Console.ReadLine());

                Console.Write("What is the bonus for accomplising it that many times? ");
                int goalBonus = int.Parse(Console.ReadLine());

                CheckListGoal checkList = new CheckListGoal(goalName, goalDescription, goalPoints, 0, goalRange, goalBonus);

                // Add to list defined as a member variable above
                _goal.Add(checkList);
            }
    }

    public void RecordEvent()
    {
       ListGoalNames();

       Console.Write("Which goal did you accomplish? ");
       int userAccomplishment = int.Parse(Console.ReadLine());

       int index = userAccomplishment -1;

       if(index >= 0 && index < _goal.Count)
        {
            Goal selectGoal = _goal[index];
            bool complete = selectGoal.IsComplete();

            if(selectGoal is SimpleGoal)
            {
                if(!selectGoal.IsComplete())
                {
                    selectGoal.RecordEvent();
                   _score += selectGoal.GetPoints();
                }
            }

            else if(selectGoal is EternalGoal)
            {
                selectGoal.RecordEvent();
                _score += selectGoal.GetPoints();
            }
            
            else if(selectGoal is CheckListGoal)
            {
                selectGoal.RecordEvent();

                if(!complete)
                {
                    _score += selectGoal.GetPoints();

                    if(selectGoal.IsComplete())
                    {
                        _score += ((CheckListGoal)selectGoal).GetBonus();
                    }
                }
            }
        {
            
        }
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file ");
        string filename = Console.ReadLine();

       using(StreamWriter outputFile = new StreamWriter("Goals.txt"))
        {
            outputFile.WriteLine(_score);

            foreach(Goal goal in _goal)
            {
                if(goal is SimpleGoal)
                {
                   outputFile.WriteLine($"{goal.GetStringRepresentation()}");
                }

                else if(goal is EternalGoal)
                {
                    outputFile.WriteLine($"{goal.GetStringRepresentation()}");
                }

                else if(goal is CheckListGoal)
                {
                    outputFile.WriteLine($"{goal.GetStringRepresentation()}");
                }
            }
        }

    }

    public void LoadGoals()
    {
        
        string filename = "Goals.txt";
        string [] lines = System.IO.File.ReadAllLines(filename);

        foreach(string line in lines)
        {
            string [] seperator = filename.Split(",");   
             
            
        }
        
         
    }
}
