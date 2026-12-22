using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 27. IComparable / IComparer для Student.
/// </summary>
public class Task27_StudentComparable : ITask
{
    public string Title => "IComparable / IComparer для Student";

    public string Description => "Научить Student сортироваться по баллу и по имени.";

    public string[] Requirements => new[]
    {
        "Класс Student: Name, AverageGrade.",
        "IComparable<Student> — сортировка по среднему баллу (по убыванию).",
        "IComparer<Student> ByNameComparer — сортировка по имени.",
        "Продемонстрировать обе сортировки."
    };

    public void Run()
    {
        var students = new List<Student>
        {
            new("Анна", 4.5),
            new("Борис", 3.8),
            new("Виктор", 4.9),
            new("Галина", 4.2)
        };

        Console.WriteLine("По баллу (убывание):");
        students.Sort();
        foreach (var s in students) Console.WriteLine($"  {s}");

        Console.WriteLine("По имени:");
        students.Sort(new ByNameComparer());
        foreach (var s in students) Console.WriteLine($"  {s}");
    }
}

public class Student : IComparable<Student>
{
    public string Name { get; }
    public double AverageGrade { get; }

    public Student(string name, double grade)
    {
        Name = name;
        AverageGrade = grade;
    }

    public int CompareTo(Student? other)
    {
        if (other is null) return 1;
        return other.AverageGrade.CompareTo(AverageGrade); // убывание
    }

    public override string ToString() => $"{Name}: {AverageGrade:F1}";
}

public class ByNameComparer : IComparer<Student>
{
    public int Compare(Student? x, Student? y)
    {
        if (x is null && y is null) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
    }
}
