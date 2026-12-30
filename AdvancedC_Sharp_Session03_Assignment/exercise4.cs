using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session03_Assignment
{
    public static class Exercise4 // Unique Email Validator
    // Exercise 4: Unique Email Validator
    {
        public static void UniqueEmailValidator()
        {
            Console.WriteLine("Exercise 4: Unique Email Validator");

            // 1. Create a HashSet<string> with a case-insensitive comparer
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 2. Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            Console.WriteLine("==============================================");

            // 3. Print Count — how many are actually stored? Explain why.
            Console.WriteLine($"Email Count: {emails.Count}");
            Console.WriteLine("Only 2 emails are stored because OrdinalIgnoreCase treats");
            Console.WriteLine("AHMED@test.com as the same as ahmed@test.com, and");
            Console.WriteLine("Sara@Test.Com as the same as sara@test.com.");

            Console.WriteLine("Stored emails:");

            foreach (string email in emails)
            {
                Console.WriteLine(email);
            }

            Console.WriteLine("==============================================");

            // 4. Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // 5. Print the result of: UnionWith, IntersectWith, ExceptWith
            HashSet<int> unionSet = new HashSet<int>(setA);
            unionSet.UnionWith(setB);

            Console.Write("UnionWith: ");
            foreach (int number in unionSet)
            {
                Console.Write($"{number} ");
            }
            Console.WriteLine();

            HashSet<int> intersectSet = new HashSet<int>(setA);
            intersectSet.IntersectWith(setB);

            Console.Write("IntersectWith: ");
            foreach (int number in intersectSet)
            {
                Console.Write($"{number} ");
            }
            Console.WriteLine();

            HashSet<int> exceptSet = new HashSet<int>(setA);
            exceptSet.ExceptWith(setB);

            Console.Write("ExceptWith: ");
            foreach (int number in exceptSet)
            {
                Console.Write($"{number} ");
            }
            Console.WriteLine();

            Console.WriteLine("==============================================");

            // 6. Use IsSubsetOf to check if {1,2} is a subset of Set A
            HashSet<int> subset = new HashSet<int> { 1, 2 };
            bool isSubset = subset.IsSubsetOf(setA);
            Console.WriteLine($"Is {{1, 2}} a subset of Set A? {isSubset}");
        }
    }
}
