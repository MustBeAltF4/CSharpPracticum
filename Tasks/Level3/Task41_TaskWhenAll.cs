using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 41. Task.WhenAll — параллельно 10 задач.
/// </summary>
public class Task41_TaskWhenAll : ITask
{
    public string Title => "Task.WhenAll — параллельно 10 задач";

    public string Description => "Запустить 10 задач параллельно и сравнить с последовательным.";

    public string[] Requirements => new[]
    {
        "Task<int> WorkAsync(int id) — Task.Delay(500), возвращает id.",
        "Последовательный запуск 10 задач в цикле с await.",
        "Параллельный запуск через Task.WhenAll.",
        "Замерить время обоих вариантов.",
        "Вывести оба времени и объяснить разницу."
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        var sw = Stopwatch.StartNew();
        var sequential = new List<int>();
        for (int i = 1; i <= 10; i++)
            sequential.Add(await WorkAsync(i));
        sw.Stop();
        long seqMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"Последовательно: {seqMs} мс, результаты: [{string.Join(", ", sequential)}]");

        sw.Restart();
        var tasks = Enumerable.Range(1, 10).Select(WorkAsync).ToArray();
        int[] parallel = await Task.WhenAll(tasks);
        sw.Stop();
        long parMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"Параллельно (WhenAll): {parMs} мс, результаты: [{string.Join(", ", parallel)}]");
        Console.WriteLine($"Параллельный вариант заметно быстрее (~{seqMs / Math.Max(parMs, 1)}x)");
    }

    private static async Task<int> WorkAsync(int id)
    {
        await Task.Delay(300);
        return id;
    }
}
