using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class GoalManager
{
    private List<Goal> goals;
    private int score;

    public GoalManager()
    {
        goals = new List<Goal>();
        score = 0;
    }

    public void AddGoal(Goal goal)
    {
        goals.Add(goal);
    }

    public int CompleteGoal(int index)
    {
        if (index >= 0 && index < goals.Count)
        {
            int pointsEarned = goals[index].CompleteGoal();

            score += pointsEarned;

            return pointsEarned;
        }

        return 0;
    }

    public List<Goal> GetGoals()
    {
        return goals;
    }

    public int GetScore()
    {
        return score;
    }

    // Creative enhancement: Player levels increase as they earn points.
    public int GetLevel()
    {
        return (score / 500) + 1;
    }

    public void SaveGoals(string filename)
    {
        List<string> lines = new List<string>();

        lines.Add($"SCORE|{score}");

        foreach (Goal goal in goals)
        {
            string description = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(goal.Description));

            if (goal is SimpleGoal)
            {
                lines.Add(
                    $"S|{description}|{goal.Points}|{goal.IsCompleted}");
            }
            else if (goal is EternalGoal)
            {
                lines.Add(
                    $"E|{description}|{goal.Points}");
            }
            else if (goal is ChecklistGoal checklist)
            {
                lines.Add(
                    $"C|{description}|{goal.Points}|{checklist.TargetCount}|{checklist.CurrentCount}|{checklist.BonusPoints}|{goal.IsCompleted}");
            }
        }

        File.WriteAllLines(filename, lines);

        Console.WriteLine("Goals saved successfully!");
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("No saved goals file was found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        goals.Clear();
        score = 0;

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            if (parts[0] == "SCORE")
            {
                score = int.Parse(parts[1]);
            }
            else
            {
                string description = Encoding.UTF8.GetString(
                    Convert.FromBase64String(parts[1]));

                int points = int.Parse(parts[2]);

                if (parts[0] == "S")
                {
                    SimpleGoal simple = new SimpleGoal(description, points);
                    simple.IsCompleted = bool.Parse(parts[3]);

                    goals.Add(simple);
                }
                else if (parts[0] == "E")
                {
                    EternalGoal eternal = new EternalGoal(description, points);

                    goals.Add(eternal);
                }
                else if (parts[0] == "C")
                {
                    int target = int.Parse(parts[3]);
                    int current = int.Parse(parts[4]);
                    int bonus = int.Parse(parts[5]);

                    ChecklistGoal checklist = new ChecklistGoal(
                        description, points, target, bonus);

                    checklist.CurrentCount = current;
                    checklist.IsCompleted = bool.Parse(parts[6]);

                    goals.Add(checklist);
                }
            }
        }

        Console.WriteLine("Goals loaded successfully!");
    }
}