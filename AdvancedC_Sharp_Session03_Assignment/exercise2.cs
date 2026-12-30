using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session03_Assignment
{
    public static class Exercise2 // Leaderboard
    // Exercise 2: Leaderboard
    {
        public static void Leaderboard()
        {
            Console.WriteLine("Exercise 2: Leaderboard");

            // 1. Add: 500="Ahmed", 200="Sara", 800="Ali", 350="Mona"
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            Console.WriteLine("==============================================");

            // 2. Print all entries (they should be sorted by score automatically)
            Console.WriteLine("Leaderboard:");

            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key} -> Player: {entry.Value}");
            }

            Console.WriteLine("==============================================");

            // 3. Access the first key and first value
            int firstKey = 0;
            string firstValue = "";
            bool isFirstEntry = true;

            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                if (isFirstEntry)
                {
                    firstKey = entry.Key;
                    firstValue = entry.Value;
                    isFirstEntry = false;
                    break;
                }
            }

            Console.WriteLine($"First Key: {firstKey}");
            Console.WriteLine($"First Value: {firstValue}");

            Console.WriteLine("==============================================");

            // 4. Check if score 500 exists
            bool score500Exists = leaderboard.ContainsKey(500);
            Console.WriteLine($"Does score 500 exist? {score500Exists}");

            Console.WriteLine("==============================================");

            // 5. Safely get the player with score 999
            if (leaderboard.TryGetValue(999, out string? player999))
            {
                Console.WriteLine($"Player with score 999: {player999}");
            }
            else
            {
                Console.WriteLine("Player with score 999: Not Found");
            }

            Console.WriteLine("==============================================");

            // 6. Remove the player with score 200 and print the updated list
            leaderboard.Remove(200);

            Console.WriteLine("Leaderboard after removing score 200:");

            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"Score: {entry.Key} -> Player: {entry.Value}");
            }
        }
    }
}
