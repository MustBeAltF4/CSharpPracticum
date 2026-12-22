using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 39. yield return — генератор чётных чисел.
/// </summary>
public class Task39_YieldEven : ITask
{
    public string Title => "yield return — генератор чётных чисел";

    public string Description => "Реализовать генератор чётных чисел через yield return.";

    public string[] Requirements => new[]
    {
        "Метод IEnumerable<int> GetEvenNumbers(int max).",
        "Реализовать через yield return, без промежуточного списка.",
        "Продемонстрировать работу в foreach.",
        "Показать ленивость — сообщение внутри генератора печатается по одному."
    };

    public void Run()
    {
        Console.WriteLine("Генератор чётных чисел до 20 (ленивый):");
        foreach (int n in GetEvenNumbers(20))
        {
            Console.WriteLine($"  Получено: {n}");
            if (n >= 10) break; // прерываем, чтобы показать ленивость
        }
        Console.WriteLine("(генерация остановилась досрочно — ленивость подтверждена)");
    }

    private static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 0; i <= max; i += 2)
        {
            Console.WriteLine($"    [генератор] yield {i}");
            yield return i;
        }
    }
}
