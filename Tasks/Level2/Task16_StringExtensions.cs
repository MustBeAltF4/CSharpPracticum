using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 16. Методы расширения для string.
/// </summary>
public class Task16_StringExtensions : ITask
{
    public string Title => "Методы расширения для string";

    public string Description => "Написать extension-методы IsPalindrome, WordCount, ReverseString.";

    public string[] Requirements => new[]
    {
        "Реализовать в статическом классе StringExtensions.",
        "Методы: IsPalindrome(), WordCount(), ReverseString().",
        "Методы должны быть public static с this string первым параметром.",
        "Продемонстрировать вызов на 2–3 строках."
    };

    public void Run()
    {
        string[] samples = { "А роза упала на лапу Азора", "Hello World", "level" };
        foreach (var s in samples)
        {
            Console.WriteLine($"Строка: «{s}»");
            Console.WriteLine($"  IsPalindrome: {s.IsPalindrome()}");
            Console.WriteLine($"  WordCount: {s.WordCount()}");
            Console.WriteLine($"  ReverseString: {s.ReverseString()}");
            Console.WriteLine();
        }
    }
}

/// <summary>
/// Методы расширения для string.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом (без учёта регистра и не-букв).
    /// </summary>
    public static bool IsPalindrome(this string s)
    {
        if (string.IsNullOrEmpty(s)) return true;
        var cleaned = new string(s.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        int l = 0, r = cleaned.Length - 1;
        while (l < r)
        {
            if (cleaned[l] != cleaned[r]) return false;
            l++; r--;
        }
        return true;
    }

    /// <summary>
    /// Количество слов в строке.
    /// </summary>
    public static int WordCount(this string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        return s.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    /// <summary>
    /// Переворот строки.
    /// </summary>
    public static string ReverseString(this string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        char[] chars = s.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}
