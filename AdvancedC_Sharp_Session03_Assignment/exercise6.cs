using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session03_Assignment
{
    public static class Exercise6 // Browser History (Undo)
    // Exercise 6: Browser History (Undo)
    {
        public static void BrowserHistoryUndo()
        {
            Console.WriteLine("Exercise 6: Browser History (Undo)");

            // Create a Stack<string> for browser history
            // 1. Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine("==============================================");

            // 2. Use Peek to see the current page (top of stack)
            string currentPage = history.Peek();
            Console.WriteLine($"Current page: {currentPage}");

            Console.WriteLine("==============================================");

            // 3. Press "back" 3 times using Pop — print each page you leave
            for (int i = 0; i < 3; i++)
            {
                string leftPage = history.Pop();
                Console.WriteLine($"Leaving: {leftPage}");
            }

            Console.WriteLine("==============================================");

            // 4. Print the current page after going back
            Console.WriteLine($"Current page after going back: {history.Peek()}");

            Console.WriteLine("==============================================");

            // 5. Try TryPop on an empty stack — what happens?
            while (history.Count > 0)
            {
                history.Pop();
            }

            bool popped = history.TryPop(out string? poppedPage);
            Console.WriteLine($"TryPop succeeded? {popped}");
            Console.WriteLine($"Popped page: {poppedPage}");
            Console.WriteLine("TryPop returns false on an empty stack and does not throw.");
        }
    }
}
