using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 43. Множественные типы исключений, порядок catch.
/// </summary>
public class Task43_ExceptionOrder : ITask
{
    public string Title => "Множественные типы исключений, порядок catch";

    public string Description => "Продемонстрировать порядок обработки исключений.";

    public string[] Requirements => new[]
    {
        "Метод, который может бросить FormatException, DivideByZeroException или CustomException.",
        "Несколько catch-блоков в правильном порядке (от частного к общему).",
        "Продемонстрировать все три сценария.",
        "finally с выводом «завершено».",
        "Объяснить в комментарии, почему порядок catch важен."
    };

    public void Run()
    {
        // Порядок catch важен: более специфичные исключения должны идти раньше,
        // иначе общий catch перехватит всё и специфичные блоки станут недостижимы.
        Demo(1);
        Demo(2);
        Demo(3);
    }

    private static void Demo(int scenario)
    {
        Console.WriteLine($"--- Сценарий {scenario} ---");
        try
        {
            ThrowSomething(scenario);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"FormatException: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"DivideByZeroException: {ex.Message}");
        }
        catch (CustomException ex)
        {
            Console.WriteLine($"CustomException: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception (общий): {ex.Message}");
        }
        finally
        {
            Console.WriteLine("завершено");
        }
        Console.WriteLine();
    }

    private static void ThrowSomething(int scenario)
    {
        switch (scenario)
        {
            case 1: throw new FormatException("Неверный формат");
            case 2: throw new DivideByZeroException("Деление на ноль");
            case 3: throw new CustomException("Своё исключение");
            default: throw new Exception("Общее");
        }
    }
}

public class CustomException : Exception
{
    public CustomException(string message) : base(message) { }
}
