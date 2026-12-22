using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 17. StringBuilder vs конкатенация (замер).
/// </summary>
public class Task17_StringBuilderBenchmark : ITask
{
    public string Title => "StringBuilder vs конкатенация";

    public string Description => "Сравнить производительность конкатенации через + и StringBuilder.";

    public string[] Requirements => new[]
    {
        "Собрать строку из 10 000 (или 100 000) чисел двумя способами.",
        "Замерить время каждого через Stopwatch.",
        "Вывести оба времени и разницу.",
        "Объяснить в комментарии, почему StringBuilder быстрее."
    };

    public void Run()
    {
        const int count = 50_000;

        // Конкатенация через + создаёт новую строку на каждой итерации (immutable),
        // что даёт O(n²) по времени и памяти. StringBuilder изменяет буфер in-place → O(n).
        var sw = Stopwatch.StartNew();
        string resultPlus = "";
        for (int i = 0; i < count; i++)
            resultPlus += i.ToString();
        sw.Stop();
        long plusMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"Конкатенация (+): {plusMs} мс, длина={resultPlus.Length}");

        sw.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < count; i++)
            sb.Append(i);
        string resultSb = sb.ToString();
        sw.Stop();
        long sbMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"StringBuilder: {sbMs} мс, длина={resultSb.Length}");
        Console.WriteLine($"Разница: {plusMs - sbMs} мс (StringBuilder быстрее)");
        Console.WriteLine($"Содержимое совпадает: {resultPlus == resultSb}");
    }
}
