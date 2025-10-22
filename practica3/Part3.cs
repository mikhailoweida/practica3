using System;
using System.Collections.Generic;
using System.Linq;

public static class Part3
{
    public static void Execute()
    {
        Console.WriteLine("\n=== Часть 3: Пользовательский тип данных ===");

        // Создаем List<Student>
        List<Student> students = new List<Student>
        {
            new Student("Иван", 20, 4.5),
            new Student("Мария", 19, 4.8),
            new Student("Петр", 21, 4.2),
            new Student("Анна", 20, 4.9)
        };

        // a) Выводим коллекцию
        Console.WriteLine("Исходная коллекция студентов:");
        foreach (var student in students)
        {
            Console.WriteLine($"  {student}");
        }

        // b) Удаляем n элементов
        students.RemoveAt(0);
        Console.WriteLine("\nПосле удаления первого элемента:");
        foreach (var student in students)
        {
            Console.WriteLine($"  {student}");
        }

        // c) Добавляем новые элементы
        students.Add(new Student("Сергей", 22, 4.1));
        students.Insert(0, new Student("Ольга", 19, 4.7));

        Console.WriteLine("\nПосле добавления новых студентов:");
        foreach (var student in students)
        {
            Console.WriteLine($"  {student}");
        }

        // d) Создаем Dictionary<int, Student>
        Dictionary<int, Student> studentDictionary = new Dictionary<int, Student>();
        for (int i = 0; i < students.Count; i++)
        {
            studentDictionary.Add(i + 100, (Student)students[i].Clone());
        }

        // e) Выводим словарь
        Console.WriteLine("\nСловарь студентов:");
        foreach (var kvp in studentDictionary)
        {
            Console.WriteLine($"  ID: {kvp.Key} -> {kvp.Value}");
        }

        // f) Поиск по значению
        Student searchStudent = new Student("Мария", 19, 4.8);
        var foundStudent = studentDictionary.FirstOrDefault(kvp => kvp.Value.Equals(searchStudent));

        Console.WriteLine($"\nПоиск студента {searchStudent.Name}:");
        if (foundStudent.Value != null)
        {
            Console.WriteLine($"  Найден: ID {foundStudent.Key} -> {foundStudent.Value}");
        }
        else
        {
            Console.WriteLine("  Студент не найден");
        }

        // Демонстрация интерфейсов сравнения
        Console.WriteLine("\n--- Демонстрация интерфейсов сравнения ---");

        // Сортировка с использованием IComparable (по имени)
        students.Sort();
        Console.WriteLine("Сортировка по имени (IComparable):");
        foreach (var student in students)
        {
            Console.WriteLine($"  {student}");
        }

        // Сортировка с использованием IComparer (по оценке)
        students.Sort(new StudentGradeComparer());
        Console.WriteLine("\nСортировка по оценке (IComparer):");
        foreach (var student in students)
        {
            Console.WriteLine($"  {student}");
        }

        // Сортировка с использованием другого компаратора (по возрасту)
        students.Sort(new StudentAgeComparer());
        Console.WriteLine("\nСортировка по возрасту (IComparer):");
        foreach (var student in students)
        {
            Console.WriteLine($"  {student}");
        }

        // Демонстрация клонирования
        Console.WriteLine("\n--- Демонстрация клонирования (ICloneable) ---");
        Student original = new Student("Тест", 20, 5.0);
        Student cloned = (Student)original.Clone();

        Console.WriteLine($"Оригинал: {original}");
        Console.WriteLine($"Клон: {cloned}");
        Console.WriteLine($"Равны по значениям? {original.Equals(cloned)}");
        Console.WriteLine($"Это один и тот же объект? {ReferenceEquals(original, cloned)}");

        // Изменяем клон и показываем, что оригинал не изменился
        cloned.Name = "Измененный Клон";
        Console.WriteLine($"\nПосле изменения клона:");
        Console.WriteLine($"Оригинал: {original}");
        Console.WriteLine($"Клон: {cloned}");
    }
}