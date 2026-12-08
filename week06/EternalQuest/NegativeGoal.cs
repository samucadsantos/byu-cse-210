// Creativity: a bad habit to avoid. Recording it costs points instead of earning them.
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int penalty)
        : base(name, description, penalty)
    {
    }

    public override int RecordEvent()
    {
        Console.WriteLine("Oops! That habit costs you points.");
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- penalty: {GetPoints()} points";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{GetName()}|{GetDescription()}|{GetPoints()}";
    }
}
