using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 18. TryParse vs try/catch.
/// </summary>
public class Task18_TryParseVsCatch : ITask
{
    public string Title => "TryParse vs try/catch";

    public string Description => "Сравнить два способа обработки некорректного ввода числа.";

    public string[] Requirements => new[]
    {
        "Способ 1: int.TryParse — вернуть bool + значение через out.",
        "Способ 2: int.Parse внутри try/catch — ловить FormatException.",
        "Оба оформить отдельными методами.",
        "Продемонстрировать на корректном и некорректном вводе."
    };

    public void Run()
    {
        string[] inputs = { "123", "abc", "-42", "12.5" };
        foreach (var input in inputs)
        {
            Console.WriteLine($"Ввод: «{input}»");
            if (TryParseMethod(input, out int v1))
                Console.WriteLine($"  TryParse: успех, значение={v1}");
            else
                Console.WriteLine("  TryParse: не удалось");

            if (ParseWithCatch(input, out int v2))
                Console.WriteLine($"  Parse+catch: успех, значение={v2}");
            else
                Console.WriteLine("  Parse+catch: не удалось");
            Console.WriteLine();
        }
    }

    private static bool TryParseMethod(string s, out int value) => int.TryParse(s, out value);

    private static bool ParseWithCatch(string s, out int value)
    {
        try
        {
            value = int.Parse(s);
            return true;
        }
        catch (FormatException)
        {
            value = 0;
            return false;
        }
        catch (OverflowException)
        {
            value = 0;
            return false;
        }
    }
}
