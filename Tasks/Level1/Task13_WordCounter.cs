using System.Text.RegularExpressions;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 13. Счётчик вхождений слов в тексте (Dictionary).
/// </summary>
public class Task13_WordCounter : ITask
{
    public string Title => "Счётчик вхождений слов (Dictionary)";

    public string Description => "Посчитать, сколько раз каждое слово встречается в тексте.";

    public string[] Requirements => new[]
    {
        "Использовать Dictionary<string, int>.",
        "Разбить текст на слова (по пробелам и знакам пунктуации).",
        "Привести слова к нижнему регистру.",
        "Вывести пары «слово → количество», отсортированные по убыванию количества."
    };

    public void Run()
    {
        string text = "The quick brown fox jumps over the lazy dog. The dog was not amused by the fox.";
        Console.WriteLine($"Текст: {text}");
        Console.WriteLine();

        var counts = CountWords(text);
        foreach (var pair in counts.OrderByDescending(p => p.Value))
            Console.WriteLine($"{pair.Key} → {pair.Value}");
    }

    private static Dictionary<string, int> CountWords(string text)
    {
        var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        string[] words = Regex.Split(text.ToLowerInvariant(), @"\W+");
        foreach (string w in words)
        {
            if (string.IsNullOrWhiteSpace(w)) continue;
            if (dict.ContainsKey(w))
                dict[w]++;
            else
                dict[w] = 1;
        }
        return dict;
    }
}
