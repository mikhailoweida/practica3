using System;
using System.Collections.Generic;

public class Student : IComparable<Student>, ICloneable
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Grade { get; set; }

    public Student(string name, int age, double grade)
    {
        Name = name;
        Age = age;
        Grade = grade;
    }

    // Реализация IComparable для сравнения по имени
    public int CompareTo(Student other)
    {
        if (other == null) return 1;
        return string.Compare(this.Name, other.Name, StringComparison.Ordinal);
    }

    // Реализация ICloneable для глубокого копирования
    public object Clone()
    {
        return new Student(this.Name, this.Age, this.Grade);
    }

    public override string ToString()
    {
        return $"Студент: {Name}, Возраст: {Age}, Оценка: {Grade}";
    }

    public override bool Equals(object obj)
    {
        if (obj is Student other)
        {
            return Name == other.Name && Age == other.Age && Grade == other.Grade;
        }
        return false;
    }

    public override int GetHashCode()
    {
        // Compatible implementation for older .NET versions
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + (Name?.GetHashCode() ?? 0);
            hash = hash * 23 + Age.GetHashCode();
            hash = hash * 23 + Grade.GetHashCode();
            return hash;
        }
    }
}

// Компаратор для сравнения по оценке
public class StudentGradeComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        return x.Grade.CompareTo(y.Grade);
    }
}

// Компаратор для сравнения по возрасту
public class StudentAgeComparer : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        return x.Age.CompareTo(y.Age);
    }
}