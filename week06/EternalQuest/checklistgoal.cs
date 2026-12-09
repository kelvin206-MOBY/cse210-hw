public class ChecklistGoal : Goal
{
    public int TargetCount { get; set; }
    public int CurrentCount { get; set; }
    public int BonusPoints { get; set; }

    public ChecklistGoal(string description, int points, int targetCount, int bonusPoints)
        : base(description, points)
    {
        TargetCount = targetCount;
        CurrentCount = 0;
        BonusPoints = bonusPoints;
    }

    public override int CompleteGoal()
    {
        if (IsCompleted)
        {
            return 0;
        }

        CurrentCount++;
        int pointsEarned = Points;

        if (CurrentCount >= TargetCount)
        {
            IsCompleted = true;
            pointsEarned += BonusPoints;
        }

        return pointsEarned;
    }
}