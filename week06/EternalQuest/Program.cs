using System;

// Exceeding requirements:
// 1. Levels: every 1000 points the user goes up one level. The menu shows the
//    current level, and a "LEVEL UP!" message appears when the user reaches a new level.
// 2. Negative goals: a new goal type (NegativeGoal) for bad habits. Every time the user
//    records it, they lose points instead of earning them. The score never goes below 0.
// 3. Input validation: the program asks again if the user types something that is not a
//    number, checks that the goal number exists, and does not let the user record a goal
//    that is already complete.
// 4. Goals are saved with "|" as separator, so descriptions can include commas.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}