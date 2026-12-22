using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 42. CancellationToken — отмена через 2 сек.
/// </summary>
public class Task42_CancellationToken : ITask
{
    public string Title => "CancellationToken — отмена через 2 сек";

    public string Description => "Реализовать долгую операцию с поддержкой отмены.";

    public string[] Requirements => new[]
    {
        "async Task LongOperationAsync(CancellationToken token) — цикл с Task.Delay(500, token) 10 раз.",
        "CancellationTokenSource, отменить через 2 секунды.",
        "Обработать OperationCanceledException.",
        "Вывести «операция отменена»."
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(2));

        try
        {
            await LongOperationAsync(cts.Token);
            Console.WriteLine("Операция завершена успешно");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операция отменена");
        }
    }

    private static async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"  Шаг {i}/10");
            await Task.Delay(500, token);
        }
    }
}
