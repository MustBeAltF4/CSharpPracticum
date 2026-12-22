using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 20. Обобщения: Swap&lt;T&gt;, Max&lt;T&gt;.
/// </summary>
public class Task20_Generics : ITask
{
    public string Title => "Обобщения: Swap<T>, Max<T>";

    public string Description => "Написать обобщённые методы Swap и Max с IComparable<T>.";

    public string[] Requirements => new[]
    {
        "Swap<T>(ref T a, ref T b) — меняет значения местами.",
        "Max<T>(T a, T b) where T : IComparable<T> — возвращает большее.",
        "Продемонстрировать на int, string, double.",
        "Swap — без ограничений, Max — с ограничением."
    };

    public void Run()
    {
        int a = 10, b = 20;
        Console.WriteLine($"До Swap: a={a}, b={b}");
        Swap(ref a, ref b);
        Console.WriteLine($"После Swap: a={a}, b={b}");
        Console.WriteLine($"Max(a,b)={Max(a, b)}");

        string s1 = "apple", s2 = "banana";
        Console.WriteLine($"Max(\"{s1}\", \"{s2}\")={Max(s1, s2)}");

        double d1 = 3.14, d2 = 2.71;
        Console.WriteLine($"Max({d1}, {d2})={Max(d1, d2)}");
    }

    public static void Swap<T>(ref T a, ref T b)
    {
        T tmp = a;
        a = b;
        b = tmp;
    }

    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) >= 0 ? a : b;
    }
}
