using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

public static class Part4
{
    private static ObservableCollection<Student> _observableStudents;

    public static void Execute()
    {
        Console.WriteLine("\n=== Часть 4: ObservableCollection<Student> ===");

        _observableStudents = new ObservableCollection<Student>();

        // Регистрируем обработчик события изменения коллекции
        _observableStudents.CollectionChanged += OnStudentsCollectionChanged;

        // Демонстрация добавления элементов
        Console.WriteLine("Добавляем студентов:");
        _observableStudents.Add(new Student("Алексей", 21, 4.3));
        _observableStudents.Add(new Student("Елена", 20, 4.6));
        _observableStudents.Add(new Student("Дмитрий", 22, 4.4));

        // Выводим текущее состояние коллекции
        PrintObservableCollection();

        // Демонстрация удаления элементов
        Console.WriteLine("\nУдаляем первого студента:");
        if (_observableStudents.Count > 0)
        {
            _observableStudents.RemoveAt(0);
        }

        PrintObservableCollection();

        // Демонстрация замены элемента
        Console.WriteLine("\nЗаменяем первый элемент:");
        if (_observableStudents.Count > 0)
        {
            _observableStudents[0] = new Student("Новый Студент", 23, 4.7);
        }

        PrintObservableCollection();

        // Демонстрация перемещения элемента
        Console.WriteLine("\nПеремещаем элементы:");
        if (_observableStudents.Count > 1)
        {
            _observableStudents.Move(0, 1);
        }

        PrintObservableCollection();

        // Демонстрация очистки коллекции
        Console.WriteLine("\nОчищаем коллекцию:");
        _observableStudents.Clear();

        PrintObservableCollection();
    }

    private static void OnStudentsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        Console.WriteLine($"\n>>> Событие CollectionChanged: {e.Action}");

        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                Console.WriteLine($"  Добавлен(ы) {e.NewItems.Count} элемент(ов):");
                foreach (Student student in e.NewItems)
                {
                    Console.WriteLine($"    - {student}");
                }
                break;

            case NotifyCollectionChangedAction.Remove:
                Console.WriteLine($"  Удален(ы) {e.OldItems.Count} элемент(ов):");
                foreach (Student student in e.OldItems)
                {
                    Console.WriteLine($"    - {student}");
                }
                break;

            case NotifyCollectionChangedAction.Replace:
                Console.WriteLine("  Заменен элемент:");
                Console.WriteLine($"    Старый: {e.OldItems[0]}");
                Console.WriteLine($"    Новый: {e.NewItems[0]}");
                break;

            case NotifyCollectionChangedAction.Reset:
                Console.WriteLine("  Коллекция полностью очищена");
                break;

            case NotifyCollectionChangedAction.Move:
                Console.WriteLine($"  Элемент перемещен с позиции {e.OldStartingIndex} на позицию {e.NewStartingIndex}");
                break;
        }
    }

    private static void PrintObservableCollection()
    {
        Console.WriteLine($"\nТекущее состояние коллекции ({_observableStudents.Count} элементов):");
        if (_observableStudents.Count == 0)
        {
            Console.WriteLine("  Коллекция пуста");
        }
        else
        {
            for (int i = 0; i < _observableStudents.Count; i++)
            {
                Console.WriteLine($"  [{i}] {_observableStudents[i]}");
            }
        }
    }
}