using System;
using System.Collections.Generic;
using System.Linq;

public static class Part2
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Часть 2: Обобщенные коллекции (Вариант 8) ===");

        // Создаем первую коллекцию List<char> и заполняем ее
        List<char> charList = new List<char> { 'A', 'B', 'C', 'D', 'E', 'F' };

        // a) Выводим коллекцию на консоль
        Console.WriteLine("Первая коллекция (List<char>):");
        PrintCollection(charList);

        // b) Удаляем n элементов
        int n = 2;
        charList.RemoveRange(0, n);
        Console.WriteLine($"\nПосле удаления {n} элементов:");
        PrintCollection(charList);

        // c) Добавляем другие элементы
        charList.Add('X');
        charList.Insert(0, 'Z');
        charList.AddRange(new char[] { 'Y', 'W' });

        Console.WriteLine("\nПосле добавления новых элементов:");
        PrintCollection(charList);

        // d) Создаем вторую коллекцию Dictionary<TKey, TValue>
        Dictionary<int, char> charDictionary = new Dictionary<int, char>();

        // Заполняем словарь данными из первой коллекции
        for (int i = 0; i < charList.Count; i++)
        {
            charDictionary.Add(i + 1, charList[i]);
        }

        // e) Выводим вторую коллекцию на консоль
        Console.WriteLine("\nВторая коллекция (Dictionary<int, char>):");
        PrintDictionary(charDictionary);

        // f) Поиск заданного значения во второй коллекции
        char searchChar = 'X';
        var foundItems = charDictionary.Where(kvp => kvp.Value == searchChar);

        Console.WriteLine($"\nПоиск значения '{searchChar}':");
        if (foundItems.Any())
        {
            foreach (var item in foundItems)
            {
                Console.WriteLine($"Найдено: ключ {item.Key}, значение {item.Value}");
            }
        }
        else
        {
            Console.WriteLine($"Значение '{searchChar}' не найдено");
        }
    }

    private static void PrintCollection<T>(IEnumerable<T> collection)
    {
        int index = 0;
        foreach (var item in collection)
        {
            Console.WriteLine($"[{index++}] = {item}");
        }
    }

    private static void PrintDictionary<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
    {
        foreach (var kvp in dictionary)
        {
            Console.WriteLine($"Ключ: {kvp.Key}, Значение: {kvp.Value}");
        }
    }
}