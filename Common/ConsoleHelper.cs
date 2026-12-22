namespace CSharpPracticum.Common;

/// <summary>
/// Вспомогательные методы для работы с консолью.
/// </summary>
public static class ConsoleHelper
{
    /// <summary>
    /// Выводит заголовок задания.
    /// </summary>
    public static void PrintTaskHeader(ITask task)
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Задание: {task.Title}");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine("Описание:");
        Console.WriteLine($"  {task.Description}");
        Console.WriteLine();
        Console.WriteLine("Требования:");
        foreach (var req in task.Requirements)
        {
            Console.WriteLine($"  - {req}");
        }
        Console.WriteLine(new string('-', 50));
        Console.WriteLine("[запуск решения...]");
        Console.WriteLine();
    }

    /// <summary>
    /// Пауза перед возвратом в меню.
    /// </summary>
    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для возврата в меню...");
        Console.ReadLine();
    }

    /// <summary>
    /// Безопасный ввод целого числа.
    /// </summary>
    public static int ReadInt(string prompt, int defaultValue = 0)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (int.TryParse(input, out int result))
            return result;
        return defaultValue;
    }

    /// <summary>
    /// Безопасный ввод числа double.
    /// </summary>
    public static double ReadDouble(string prompt, double defaultValue = 0)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (double.TryParse(input, out double result))
            return result;
        return defaultValue;
    }

    /// <summary>
    /// Чтение строки.
    /// </summary>
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }
}
