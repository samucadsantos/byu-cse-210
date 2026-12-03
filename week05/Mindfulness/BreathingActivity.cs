using System;
using System.Threading;

public class BreathingActivity : Activity
{
    private int _breathSeconds;

    public BreathingActivity()
        : base("Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
        _breathSeconds = 5;
    }

    protected override void PerformActivity()
    {
        DateTime endTime = GetEndTime();

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in...  ");
            ShowCountDown(_breathSeconds);
            Console.WriteLine();
            ShowBreathBar(true);

            Console.Write("Breathe out... ");
            ShowCountDown(_breathSeconds);
            Console.WriteLine();
            ShowBreathBar(false);
        }
    }

    // A bar that grows (breathing in) or shrinks (breathing out). It moves quickly
    // at first and slows down as the breath comes to its end.
    private void ShowBreathBar(bool breathingIn)
    {
        int width = 20;

        for (int step = 1; step <= width; step++)
        {
            int length = breathingIn ? step : width - step;
            Console.Write("\r" + new string('~', length).PadRight(width));
            Thread.Sleep(20 + step * step / 2);
        }

        Console.Write("\r" + new string(' ', width) + "\r");
    }
}
