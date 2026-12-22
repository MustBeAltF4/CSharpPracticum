using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 37. Мемоизация Фибоначчи через Dictionary.
/// </summary>
public class Task37_FibonacciMemo : ITask
{
    public string Title => "Мемоизация Фибоначчи через Dictionary";

    public string Description => "Реализовать мемоизированную функцию Фибоначчи и сравнить с обычной.";

    public string[] Requirements => new[]
    {
        "Обычная рекурсивная версия.",
        "Мемоизированная версия с Dictionary<int, long>.",
        "Замерить время обеих на N = 30–35 через Stopwatch.",
        "Вывести оба времени и разницу."
    };

    private readonly Dictionary<int, long> _memo = new();

    public void Run()
    {
        int n = 35;

        var sw = Stopwatch.StartNew();
        long r1 = FibNaive(n);
        sw.Stop();
        long naiveMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"Наивный Fib({n}) = {r1}, время: {naiveMs} мс");

        _memo.Clear();
        sw.Restart();
        long r2 = FibMemo(n);
        sw.Stop();
        long memoMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"Мемо Fib({n}) = {r2}, время: {memoMs} мс");
        Console.WriteLine($"Разница: {naiveMs - memoMs} мс, результаты совпадают: {r1 == r2}");
    }

    private static long FibNaive(int n)
    {
        if (n <= 1) return n;
        return FibNaive(n - 1) + FibNaive(n - 2);
    }

    private long FibMemo(int n)
    {
        if (n <= 1) return n;
        if (_memo.TryGetValue(n, out long v)) return v;
        long result = FibMemo(n - 1) + FibMemo(n - 2);
        _memo[n] = result;
        return result;
    }
}
