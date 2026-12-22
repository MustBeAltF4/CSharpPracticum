using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 36. Дубликаты в List (HashSet + GroupBy).
/// </summary>
public class Task36_Duplicates : ITask
{
    public string Title => "Дубликаты в List (HashSet + GroupBy)";

    public string Description => "Найти дубликаты в списке чисел двумя способами.";

    public string[] Requirements => new[]
    {
        "Способ 1: через HashSet — при добавлении проверять Contains.",
        "Способ 2: через LINQ GroupBy.Where(g => g.Count() > 1).",
        "Оба способа оформить отдельными методами.",
        "Продемонстрировать на списке с повторяющимися значениями."
    };

    public void Run()
    {
        var list = new List<int> { 1, 2, 3, 2, 4, 5, 3, 6, 1, 7 };
        Console.WriteLine("Список: " + string.Join(", ", list));

        var d1 = FindDuplicatesHashSet(list);
        var d2 = FindDuplicatesLinq(list);

        Console.WriteLine("HashSet: " + string.Join(", ", d1.OrderBy(x => x)));
        Console.WriteLine("LINQ:    " + string.Join(", ", d2.OrderBy(x => x)));
    }

    private static List<int> FindDuplicatesHashSet(List<int> list)
    {
        var seen = new HashSet<int>();
        var dups = new HashSet<int>();
        foreach (int x in list)
        {
            if (!seen.Add(x))
                dups.Add(x);
        }
        return dups.ToList();
    }

    private static List<int> FindDuplicatesLinq(List<int> list) =>
        list.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
}
