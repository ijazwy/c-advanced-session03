# Advanced C# Session 03 Assignment


Exercises 1–6 are implemented in their own files and run from Program.cs. The program compiled and produced the expected results.

Exercise 1 — Student Grade Manager (List<int>)
Starts with grades 85, 92, 78, 95, 88, 70, 100, 65. Prints Count 8, first grade 85, and last grade 65. After sorting, the first grade above 90 is 92. Failing grades below 75 are 65 and 70; after removing them, 78, 85, 88, 92, 95, and 100 remain. A grade of 100 exists, and each remaining grade is printed as "Grade: X".

Exercise 2 — Leaderboard (SortedDictionary<int, string>)
Entries print sorted by score: Sara 200, Mona 350, Ahmed 500, Ali 800. The first key/value is 200 / Sara. Score 500 exists, score 999 is not found, and removing 200 leaves Mona, Ahmed, and Ali.

Exercise 3 — Phone Book (Dictionary<string, string>)
Omar is added with []. Add("Ahmed", ...) throws and the error is printed. TryAdd returns False. Kareem is missing, so the fallback is Not Found. Keys and values each print on one line.

Exercise 4 — Unique Email Validator (HashSet<string>)
Count is 2, because OrdinalIgnoreCase treats AHMED@test.com as the same as ahmed@test.com, and Sara@Test.Com as the same as sara@test.com. Union is 1–8, intersection is 4 5, except is 1 2 3, and {1,2} is a subset of Set A.

Exercise 5 — Print Queue (Queue<string>)
Peek shows Report.pdf without removing it. Documents print in enqueue order. TryDequeue on the empty queue returns false and does not throw.

Exercise 6 — Browser History (Stack<string>)
The current page is claude.ai. Going back three times leaves claude.ai, youtube.com, and stackoverflow.com, then the current page is github.com. After the stack is emptied, TryPop returns false and does not throw.