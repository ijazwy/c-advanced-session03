using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session03_Assignment
{
    public static class Exercise1 // Student Grade Manager
    // Exercise 1: Student Grade Manager
    {
        public static void StudentGradeManager()
        {
            // 1. Create a collection with grades
            List<int> grades = new List<int>
            {
                85, 92, 78, 95, 88, 70, 100, 65
            };

            // 2. Print collection, Count, first and last grade
            Console.WriteLine("Original Grades:");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades[0]}");
            Console.WriteLine($"Last Grade: {grades[grades.Count - 1]}");

            Console.WriteLine("==============================================");
            // 3. Sort grades ascending
            grades.Sort();

            Console.WriteLine("\nSorted Grades:");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            // 4. Get the first grade above 90
            int firstAbove90 = -1;

            foreach (int grade in grades)
            {
                if (grade > 90)
                {
                    firstAbove90 = grade;
                    break;
                }
            }

            Console.WriteLine("==============================================");

            Console.WriteLine($"\nFirst grade above 90: {firstAbove90}");


            // 5. Get all grades below 75
            List<int> failingGrades = new List<int>();

            foreach (int grade in grades)
            {
                if (grade < 75)
                {
                    failingGrades.Add(grade);
                }
            }

            Console.WriteLine("==============================================");

            Console.WriteLine("\nFailing Grades:");

            foreach (int grade in failingGrades)
            {
                Console.WriteLine(grade);
            }

            Console.WriteLine("==============================================");

            // 6. Remove all failing grades
            grades.RemoveAll(grade => grade < 75);

            Console.WriteLine("\nGrades after removing failing grades:");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            Console.WriteLine("==============================================");


            // 7. Check if any grade equals 100
            bool hasFullMark = false;

            foreach (int grade in grades)
            {
                if (grade == 100)
                {
                    hasFullMark = true;
                    break;
                }
            }


            Console.WriteLine($"\nDoes any student have 100? {hasFullMark}");

            Console.WriteLine("==============================================");

            // 8. Create List<string> where each grade becomes "Grade: X"
            List<string> gradeDescriptions = new List<string>();

            foreach (int grade in grades)
            {
                gradeDescriptions.Add($"Grade: {grade}");
            }

            Console.WriteLine("\nGrade Descriptions:");

            foreach (string description in gradeDescriptions)
            {
                Console.WriteLine(description);
            }
        }
    }
}
