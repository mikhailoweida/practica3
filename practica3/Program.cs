using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Practice 3: Collections and Interfaces ===\n");

        // Part 1: Non-generic ArrayList collection
        Part1.Execute();

        // Part 2: Generic collections (Variant 8)
        Part2.Execute();

        // Part 3: Custom data type
        Part3.Execute();

        // Part 4: Observable collection
        Part4.Execute();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}