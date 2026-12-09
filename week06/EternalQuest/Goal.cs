public class Goal
{
    public string Description { get; set; }
    public int Points { get; set; }
    public bool IsCompleted { get; set; }

    public Goal(string description, int points)
    {
        Description = description;
        Points = points;
        IsCompleted = false;
    }

    public virtual int CompleteGoal()
    {
        IsCompleted = true;
        return Points;
    }

}