using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 12. Палиндром (без учёта регистра/пробелов).
/// </summary>
public class Task12_Palindrome : ITask
{
    public string Title => "Палиндром (без учёта регистра/пробелов)";

    public string Description => "Проверить, является ли строка палиндромом, игнорируя регистр и пробелы/пунктуацию.";

    public string[] Requirements => new[]
    {
        "Игнорировать регистр (ToLower/ToUpper).",
        "Игнорировать пробелы и знаки пунктуации (или хотя бы пробелы).",
        "Не использовать LINQ Reverse.",
        "Пустая строка и строка из одного символа — палиндром."
    };

    public void Run()
    {
        string[] tests =
        {
            "А роза упала на лапу Азора",
            "hello",
            "a",
            "",
            "Level",
            "A man, a plan, a canal: Panama"
        };

        foreach (var t in tests)
        {
            Console.WriteLine($"«{t}» → {IsPalindrome(t)}");
        }

        Console.Write("Введите свою строку (или Enter, чтобы пропустить): ");
        string input = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(input))
            Console.WriteLine($"«{input}» → {IsPalindrome(input)}");
    }

    private static bool IsPalindrome(string s)
    {
        if (string.IsNullOrEmpty(s)) return true;

        var sb = new StringBuilder();
        foreach (char c in s.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c))
                sb.Append(c);
        }

        string cleaned = sb.ToString();
        int left = 0, right = cleaned.Length - 1;
        while (left < right)
        {
            if (cleaned[left] != cleaned[right])
                return false;
            left++;
            right--;
        }
        return true;
    }
}
