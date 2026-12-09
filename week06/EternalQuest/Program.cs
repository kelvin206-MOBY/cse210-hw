using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        while (true)
        {
            Console.WriteLine("\n========== ETERNAL QUEST ==========");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Display Score");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("Select an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                {
                    Console.WriteLine("\nSelect Goal Type:");
                    Console.WriteLine("1. Simple Goal");
                    Console.WriteLine("2. Eternal Goal");
                    Console.WriteLine("3. Checklist Goal");

                    Console.Write("Your choice: ");
                    string goalType = Console.ReadLine();

                    Console.Write("Enter goal description: ");
                    string description = Console.ReadLine();

                    Console.Write("Enter points: ");
                    int points = int.Parse(Console.ReadLine());

                    switch (goalType)
                    {
                        case "1":
                        {
                            SimpleGoal simple = new SimpleGoal(description, points);
                            manager.AddGoal(simple);

                            Console.WriteLine("Simple goal created successfully!");
                            break;
                        }

                        case "2":
                        {
                            EternalGoal eternal = new EternalGoal(description, points);
                            manager.AddGoal(eternal);

                            Console.WriteLine("Eternal goal created successfully!");
                            break;
                        }

                        case "3":
                        {
                            Console.Write("Enter target count: ");
                            int target = int.Parse(Console.ReadLine());

                            Console.Write("Enter bonus points: ");
                            int bonus = int.Parse(Console.ReadLine());

                            ChecklistGoal checklist = new ChecklistGoal(
                                description, points, target, bonus);

                            manager.AddGoal(checklist);

                            Console.WriteLine("Checklist goal created successfully!");
                            break;
                        }

                        default:
                            Console.WriteLine("Invalid goal type.");
                            break;
                    }

                    break;
                }

                case "2":
                {
                    List<Goal> goals = manager.GetGoals();

                    Console.WriteLine("\n========== YOUR GOALS ==========");

                    for (int i = 0; i < goals.Count; i++)
                    {
                        Goal goal = goals[i];

                        Console.WriteLine(
                            $"{i + 1}. {goal.Description} - {goal.Points} points");

                        if (goal is ChecklistGoal checklist)
                        {
                            Console.WriteLine(
                                $"   Progress: {checklist.CurrentCount}/{checklist.TargetCount}");

                            Console.WriteLine(
                                $"   Status: {(checklist.IsCompleted ? "Completed" : "In Progress")}");
                        }
                        else
                        {
                            Console.WriteLine(
                                $"   Status: {(goal.IsCompleted ? "Completed" : "In Progress")}");
                        }
                    }

                    break;
                }

                case "3":
                {
                    List<Goal> allGoals = manager.GetGoals();

                    if (allGoals.Count == 0)
                    {
                        Console.WriteLine("You have no goals to record.");
                        break;
                    }

                    Console.WriteLine("\nSelect a goal to record:");

                    for (int i = 0; i < allGoals.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {allGoals[i].Description}");
                    }

                    Console.Write("Which goal did you accomplish? ");
                    int goalNumber = int.Parse(Console.ReadLine());

                    int pointsEarned = manager.CompleteGoal(goalNumber - 1);

                    if (pointsEarned > 0)
                    {
                        Console.WriteLine(
                            $"Congratulations! You earned {pointsEarned} points.");
                    }
                    else
                    {
                        Console.WriteLine(
                            "Invalid goal number or no points earned.");
                    }

                    break;
                }

                
                
                    case "4":
                {
                     Console.WriteLine($"Your total score is: {manager.GetScore()} points.");
                     Console.WriteLine($"Your current level is: {manager.GetLevel()}");

                     break;
                }
                

                case "5":
                {
                    Console.WriteLine("Save functionality will be implemented next.");
                    break;
                }

                case "6":
                {
                    Console.WriteLine("Load functionality will be implemented next.");
                    break;
                }

                case "7":
                {
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    return;
                }

                default:
                {
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
                }
            }
        }
    }
}