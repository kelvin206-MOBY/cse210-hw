public class SimpleGoal : Goal
{
    public SimpleGoal(string goalDescription, int points)
        : base(goalDescription, points)
    {
    }

    public override int CompleteGoal()
  {
    if (!IsCompleted)
    {
        return base.CompleteGoal();
    }
    return 0;
  }
}