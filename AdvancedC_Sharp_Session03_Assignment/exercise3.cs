using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session03_Assignment
{
    public static class Exercise3 // Phone Book
    // Exercise 3: Phone Book
    {
        public static void PhoneBook()
        {
            Console.WriteLine("Exercise 3: Phone Book");

            // 1. Create a Collection with 4 contacts (name → phone number)
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "01012345678" },
                { "Sara", "01123456789" },
                { "Ali", "01234567890" },
                { "Mona", "01545678901" }
            };

            Console.WriteLine("==============================================");

            // 2. Add a new contact using [] syntax (add or update)
            phoneBook["Omar"] = "01099887766";
            Console.WriteLine($"Added Omar: {phoneBook["Omar"]}");

            Console.WriteLine("==============================================");

            // 3. Try adding a duplicate using .Add() — catch the exception and print the error
            try
            {
                phoneBook.Add("Ahmed", "01000000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Add() error: {ex.Message}");
            }

            Console.WriteLine("==============================================");

            // 4. Try adding a duplicate using .TryAdd() — print whether it succeeded
            bool tryAddSucceeded = phoneBook.TryAdd("Ahmed", "01000000000");
            Console.WriteLine($"TryAdd(\"Ahmed\") succeeded? {tryAddSucceeded}");

            Console.WriteLine("==============================================");

            // 5. Search for a contact that doesn't exist
            bool kareemExists = phoneBook.ContainsKey("Kareem");
            Console.WriteLine($"Does Kareem exist? {kareemExists}");

            Console.WriteLine("==============================================");

            // 6. Get a contact with a fallback of "Not Found"
            string kareemPhone = phoneBook.GetValueOrDefault("Kareem", "Not Found");
            Console.WriteLine($"Kareem: {kareemPhone}");

            Console.WriteLine("==============================================");

            // 7. Print all Keys on one line, then all Values on another line
            Console.Write("Keys: ");

            foreach (string name in phoneBook.Keys)
            {
                Console.Write($"{name} ");
            }

            Console.WriteLine();
            Console.Write("Values: ");

            foreach (string phone in phoneBook.Values)
            {
                Console.Write($"{phone} ");
            }

            Console.WriteLine();
        }
    }
}
