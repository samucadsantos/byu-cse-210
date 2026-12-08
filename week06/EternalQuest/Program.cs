// Eternal Quest
//
// Exceeding the requirements:
// 1. Leveling system: every 1000 points the player levels up and earns a new rank
//    (Novice, Apprentice, Seeker, Adventurer, Champion, Hero, Legend). The menu shows the
//    current level and how many points are left, and a "LEVEL UP!" message appears when it happens.
// 2. Negative goals (NegativeGoal): bad habits that cost points each time they are recorded.
//    The score never goes below zero.
// 3. Input validation: empty text and non-positive numbers are rejected, invalid menu and goal
//    numbers are handled, and loading a missing or corrupted file shows a message instead of crashing.
// 4. Save files use '|' as the separator, so names and descriptions may contain commas.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
