using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 34. LINQ: группировка слов по первой букве.
/// </summary>
public class Task34_LinqWordGroups : ITask
{
    public string Title => "LINQ: группировка слов по первой букве";

    public string Description => "Сгруппировать слова по первой букве через LINQ.";

    public string[] Requirements => new[]
    {
        "Список слов (10+).",
        "GroupBy(w => w[0]).",
        "Отсортировать группы по первой букве.",
        "Внутри группы — отсортировать слова.",
        "Вывести «Буква: слово1, слово2, ...»."
    };

    public void Run()
    {
        var words = new List<string>
        {
            "яблоко", "банан", "апельсин", "арбуз", "груша",
            "виноград", "дыня", "киви", "лимон", "мандарин",
            "ананас", "персик", "слива"
        };

        var groups = words
            .GroupBy(w => char.ToUpper(w[0]))
            .OrderBy(g => g.Key);

        foreach (var g in groups)
        {
            var sorted = g.OrderBy(w => w);
            Console.WriteLine($"{g.Key}: {string.Join(", ", sorted)}");
        }
    }
}
