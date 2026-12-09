public class EternalGoal : Goal
{
	public EternalGoal(string description, int points) : base(description, points)
	{
	}

    public override int CompleteGoal()
    {
        return Points;
    }
}