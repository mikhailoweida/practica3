using System;
using System.Collections;

public static class Part1
{
    public static void Execute()
    {
        Console.WriteLine("=== Part 1: Non-generic ArrayList Collection ===");

        // a) Create ArrayList and fill with 5 random numbers
        ArrayList arrayList = new ArrayList();
        Random random = new Random();

        for (int i = 0; i < 5; i++)
        {
            arrayList.Add(random.Next(1, 101));
        }

        Console.WriteLine("After adding 5 random numbers:");
        PrintArrayList(arrayList);

        // b) Add a string
        arrayList.Add("Hello World");
        Console.WriteLine("\nAfter adding a string:");
        PrintArrayList(arrayList);

        // c) Remove specified element (second element)
        if (arrayList.Count > 1)
        {
            arrayList.RemoveAt(1);
            Console.WriteLine("\nAfter removing the second element:");
            PrintArrayList(arrayList);
        }

        // d) Print element count and collection
        Console.WriteLine($"\nNumber of elements: {arrayList.Count}");
        Console.WriteLine("Collection:");
        PrintArrayList(arrayList);

        // e) Search for specified value
        int searchValue = 42;
        int index = arrayList.IndexOf(searchValue);
        if (index != -1)
        {
            Console.WriteLine($"Value {searchValue} found at position {index}");
        }
        else
        {
            Console.WriteLine($"Value {searchValue} not found in collection");
        }

        // Search for string
        string searchString = "Hello World";
        int stringIndex = arrayList.IndexOf(searchString);
        if (stringIndex != -1)
        {
            Console.WriteLine($"String '{searchString}' found at position {stringIndex}");
        }
    }

    private static void PrintArrayList(ArrayList list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine($"[{i}] = {list[i]} (type: {list[i]?.GetType().Name})");
        }
    }
}