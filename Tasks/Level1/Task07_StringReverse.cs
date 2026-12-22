using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 7. Реверс строки без LINQ.
/// </summary>
public class Task07_StringReverse : ITask
{
    public string Title => "Реверс строки без LINQ";

    public string Description => "Перевернуть введённую строку без Array.Reverse и LINQ.";

    public string[] Requirements => new[]
    {
        "Не использовать Array.Reverse и LINQ.",
        "Реализовать через цикл for от конца к началу (или через char[] и swap).",
        "Пустая строка и строка из одного символа — обрабатываются корректно."
    };

    public void Run()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine() ?? string.Empty;
        string reversed = Reverse(input);
        Console.WriteLine($"Реверс: «{reversed}»");
    }

    /// <summary>
    /// Переворот строки вручную.
    /// </summary>
    private static string Reverse(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length == 1)
            return s;

        char[] chars = s.ToCharArray();
        int left = 0, right = chars.Length - 1;
        while (left < right)
        {
            (chars[left], chars[right]) = (chars[right], chars[left]);
            left++;
            right--;
        }
        return new string(chars);
    }
}
