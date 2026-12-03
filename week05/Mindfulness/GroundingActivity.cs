using System;

public class GroundingActivity : Activity
{
    private string[] _senses =
    {
        "things you can SEE",
        "things you can FEEL",
        "things you can HEAR",
        "things you can SMELL",
        "thing you can TASTE"
    };

    public GroundingActivity()
        : base("Grounding Activity",
            "This activity will help you calm down and come back to the present moment using the 5-4-3-2-1 technique: you will notice things around you with each of your senses.")
    {
    }

    protected override void PerformActivity()
    {
        DateTime endTime = GetEndTime();
        int pausePerItem = Math.Max(2, GetDuration() / 15);

        while (DateTime.Now < endTime)
        {
            for (int i = 0; i < _senses.Length && DateTime.Now < endTime; i++)
            {
                int amount = _senses.Length - i;
                Console.WriteLine();
                Console.WriteLine($"Notice {amount} {_senses[i]}.");

                for (int j = 1; j <= amount && DateTime.Now < endTime; j++)
                {
                    Console.Write($"  {j}... ");
                    ShowSpinner(pausePerItem);
                    Console.WriteLine();
                }
            }
        }
    }
}
