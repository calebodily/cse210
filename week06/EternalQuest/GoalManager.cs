using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        int option = 0;
        while (option != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options: ");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.WriteLine("Select a choice from the menu: ");
            option = int.Parse(Console.ReadLine());

            if (option == 1)
            {
                CreateGoal();
            }
            else if (option == 2)
            {
                ListGoalDetails();
            }
            else if (option == 3)
            {
                SaveGoals();
            }
            else if (option == 4)
            {
                LoadGoals();
            }
            else if (option == 5)
            {
                RecordEvent();
            }
            else if (option == 6)
            {
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine("Invalid option. Please try again!");
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine("");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("");
        Console.WriteLine("Your Goals: ");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals");
            return;
        }

        ListGoalNames();
    }

    public void CreateGoal()
    {
        int goalType = 0;
        while (goalType != 1 && goalType != 2 && goalType != 3)
        {
            Console.WriteLine("The types of Goals are: ");
            Console.WriteLine("1. Simple Goal");
            Console.WriteLine("2. Eternal Goal");
            Console.WriteLine("3. Checklist Goal");
            Console.WriteLine("What type of goal would you like to create? ");
            goalType = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("What is the name of your goal?");
        string name = Console.ReadLine();

        Console.WriteLine("What is a short description of the goal? ");
        string description = Console.ReadLine();
        Console.WriteLine("How many points is this goal worth? ");
        int points = int.Parse(Console.ReadLine());

        if (goalType == 1)
        {
            SimpleGoal goal = new SimpleGoal(name, description, points);

            _goals.Add(goal);
        }
        else if (goalType == 2)
        {
            EternalGoal goal = new EternalGoal(name, description, points);

            _goals.Add(goal);
        }
        else if (goalType == 3)
        {
            Console.Write("How many times does this goal need to be completed? ");
            int target = int.Parse(Console.ReadLine());
            Console.WriteLine("How many bonus point will you recieve upon completion? ");
            int bonus = int.Parse(Console.ReadLine());

            ChecklistGoal goal = new ChecklistGoal(name, description, points, target, bonus);

            _goals.Add(goal);
        }
        else
        {
            Console.WriteLine("Invalid option. Please try again!");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals");
            return;
        }

        ListGoalNames();

        Console.WriteLine("Which goal did you accomplish ");
        int choice = int.Parse(Console.ReadLine()) - 1;

        if (choice < 0 || choice >= _goals.Count)
        {
            Console.WriteLine("Invalid goal selection!");
            return;
        }

        Goal goal = _goals[choice];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete!");
            return;
        }

        goal.RecordEvent();

        int Points = goal.GetPoints();

        if (goal is ChecklistGoal checklist && checklist.IsComplete())
        {
            Points += checklist.GetBonus();
        }

        _score += Points;

        Console.WriteLine($"You gained {Points} points!");
    }

    public void SaveGoals()
    {
        Console.WriteLine("What filename do you want to save your goals to? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved!");
    }

    public void LoadGoals()
    {
        _goals.Clear();

        Console.WriteLine("What filename do you want to load your goals from? ");
        string filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("/");

            string goalType = parts[0];

            if (goalType == "SimpleGoal")
            {
                SimpleGoal goal = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));

                if (bool.Parse(parts[4]))
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
            else if (goalType == "EternalGoal")
            {
                EternalGoal goal = new EternalGoal(parts[1], parts[2], int.Parse(parts[3]));

                _goals.Add(goal);
            }
            else if (goalType == "ChecklistGoal")
            {
                ChecklistGoal goal = new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[5]), int.Parse(parts[6]));
                int completed = int.Parse(parts[4]);

                for (int j = 0; j < completed; j++)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
        }
        
        Console.WriteLine("Goals loaded!");
    }
}