using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 38. List&lt;T&gt; vs LinkedList&lt;T&gt; (бенчмарк).
/// </summary>
public class Task38_ListVsLinkedList : ITask
{
    public string Title => "List vs LinkedList (бенчмарк вставки)";

    public string Description => "Сравнить вставку в середину List и LinkedList.";

    public string[] Requirements => new[]
    {
        "Создать List и LinkedList по 100 000 элементов.",
        "Вставить 1000 элементов в середину каждой коллекции.",
        "Замерить время через Stopwatch.",
        "Вывести оба времени и объяснить результат."
    };

    public void Run()
    {
        const int size = 100_000;
        const int inserts = 1_000;

        var list = new List<int>(size);
        for (int i = 0; i < size; i++) list.Add(i);

        var linked = new LinkedList<int>();
        for (int i = 0; i < size; i++) linked.AddLast(i);

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < inserts; i++)
            list.Insert(list.Count / 2, i);
        sw.Stop();
        long listMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"List.Insert в середину ({inserts} раз): {listMs} мс");

        // LinkedList: находим середину один раз, затем вставляем
        sw.Restart();
        var mid = linked.First;
        for (int i = 0; i < size / 2 && mid != null; i++)
            mid = mid.Next;
        for (int i = 0; i < inserts; i++)
        {
            if (mid != null)
                linked.AddAfter(mid, i);
        }
        sw.Stop();
        long linkedMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"LinkedList.AddAfter в середину ({inserts} раз): {linkedMs} мс");

        // LinkedList быстрее на вставке (O(1) при известном узле),
        // List медленнее из-за сдвига элементов (O(n)).
        // Но поиск по индексу в LinkedList — O(n), в List — O(1).
        Console.WriteLine("Вывод: LinkedList быстрее на вставке при известном узле, List — на доступе по индексу.");
    }
}
