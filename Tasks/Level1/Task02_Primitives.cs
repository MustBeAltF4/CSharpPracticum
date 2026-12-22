using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 2. Переменные примитивных типов.
/// </summary>
public class Task02_Primitives : ITask
{
    public string Title => "Переменные примитивных типов";

    public string Description => "Объявить переменные всех примитивных типов и вывести их значения и типы.";

    public string[] Requirements => new[]
    {
        "Объявить минимум: int, long, double, float, decimal, bool, char, string.",
        "Для каждой переменной вывести значение и GetType().Name.",
        "decimal — с суффиксом m, float — с f."
    };

    public void Run()
    {
        int i = 42;
        long l = 1_000_000_000L;
        double d = 3.14159;
        float f = 2.71828f;
        decimal m = 99.99m;
        bool b = true;
        char c = 'A';
        string s = "Hello";

        Print("int", i);
        Print("long", l);
        Print("double", d);
        Print("float", f);
        Print("decimal", m);
        Print("bool", b);
        Print("char", c);
        Print("string", s);
    }

    private static void Print(string name, object value)
    {
        Console.WriteLine($"{name} = {value} ({value.GetType().Name})");
    }
}
