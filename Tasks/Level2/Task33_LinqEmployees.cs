using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 33. LINQ: сотрудники.
/// </summary>
public class Task33_LinqEmployees : ITask
{
    public string Title => "LINQ: сотрудники (top-3, avg, фильтр)";

    public string Description => "LINQ-запросы по списку сотрудников.";

    public string[] Requirements => new[]
    {
        "Класс Employee: Name, Age, Salary, Department.",
        "Список из 10+ сотрудников.",
        "Топ-3 по зарплате (убывание).",
        "Средняя зарплата по каждому отделу.",
        "Сотрудники старше 30."
    };

    public void Run()
    {
        var employees = new List<Employee>
        {
            new("Иван", 28, 80000, "IT"),
            new("Мария", 35, 95000, "IT"),
            new("Пётр", 42, 70000, "HR"),
            new("Анна", 31, 110000, "IT"),
            new("Сергей", 25, 60000, "Sales"),
            new("Ольга", 38, 85000, "HR"),
            new("Дмитрий", 45, 120000, "IT"),
            new("Елена", 29, 75000, "Sales"),
            new("Алексей", 33, 90000, "Sales"),
            new("Наталья", 27, 65000, "HR"),
            new("Виктор", 50, 130000, "IT")
        };

        Console.WriteLine("Топ-3 по зарплате:");
        foreach (var e in employees.OrderByDescending(e => e.Salary).Take(3))
            Console.WriteLine($"  {e.Name}: {e.Salary}");

        Console.WriteLine("\nСредняя зарплата по отделам:");
        foreach (var g in employees.GroupBy(e => e.Department))
            Console.WriteLine($"  {g.Key}: {g.Average(e => e.Salary):F0}");

        Console.WriteLine("\nСтарше 30:");
        foreach (var e in employees.Where(e => e.Age > 30))
            Console.WriteLine($"  {e.Name}, {e.Age} лет");
    }
}

public class Employee
{
    public string Name { get; }
    public int Age { get; }
    public decimal Salary { get; }
    public string Department { get; }

    public Employee(string name, int age, decimal salary, string department)
    {
        Name = name;
        Age = age;
        Salary = salary;
        Department = department;
    }
}
