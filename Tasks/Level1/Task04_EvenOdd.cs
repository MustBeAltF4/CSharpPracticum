using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 4. Чётность числа (два способа).
/// </summary>
public class Task04_EvenOdd : ITask
{
    public string Title => "Чётность числа (два способа)";

    public string Description => "Определить, чётное ли введённое число двумя способами.";

    public string[] Requirements => new[]
    {
        "Способ 1: через % 2 == 0.",
        "Способ 2: через тернарный оператор ? :.",
        "Оба способа реализовать отдельными методами.",
        "Вывести результат обоих способов."
    };

    public void Run()
    {
        Console.Write("Введите целое число: ");
        if (!int.TryParse(Console.ReadLine(), out int n))
        {
            Console.WriteLine("Некорректный ввод.");
            return;
        }

        Console.WriteLine($"Способ 1 (%): {(IsEvenModulo(n) ? "чётное" : "нечётное")}");
        Console.WriteLine($"Способ 2 (тернарный): {IsEvenTernary(n)}");
    }

    /// <summary>
    /// Проверка чётности через остаток от деления.
    /// </summary>
    private static bool IsEvenModulo(int n) => n % 2 == 0;

    /// <summary>
    /// Проверка чётности через тернарный оператор.
    /// </summary>
    private static string IsEvenTernary(int n) => n % 2 == 0 ? "чётное" : "нечётное";
}
