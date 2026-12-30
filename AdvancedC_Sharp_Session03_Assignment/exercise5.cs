using System;
using System.Collections.Generic;

namespace AdvancedC_Sharp_Session03_Assignment
{
    public static class Exercise5 // Print Queue Simulator
    // Exercise 5: Print Queue Simulator
    {
        public static void PrintQueueSimulator()
        {
            Console.WriteLine("Exercise 5: Print Queue Simulator");

            // Create a Queue<string> and enqueue 5 documents
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            Console.WriteLine("==============================================");

            // 1. Print the queue contents and Count
            Console.WriteLine("Queue contents:");

            foreach (string document in printQueue)
            {
                Console.WriteLine(document);
            }

            Console.WriteLine($"Count: {printQueue.Count}");

            Console.WriteLine("==============================================");

            // 2. Use Peek to see which document will print next (without removing)
            string nextDocument = printQueue.Peek();
            Console.WriteLine($"Next document to print: {nextDocument}");
            Console.WriteLine($"Count after Peek: {printQueue.Count}");

            Console.WriteLine("==============================================");

            // 3. Process the queue: Dequeue each document and print "Printing: [name]"
            while (printQueue.Count > 0)
            {
                string document = printQueue.Dequeue();
                Console.WriteLine($"Printing: [{document}]");
            }

            Console.WriteLine("==============================================");

            // 4. Try TryDequeue on the now-empty queue — what happens?
            bool dequeued = printQueue.TryDequeue(out string? result);
            Console.WriteLine($"TryDequeue succeeded? {dequeued}");
            Console.WriteLine($"Result: {result}");
            Console.WriteLine("TryDequeue returns false on an empty queue and does not throw.");
        }
    }
}
