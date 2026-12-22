using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 5. Таблица умножения 10×10.
/// </summary>
public class Task05_MultiplicationTable : ITask
{
    public string Title => "Таблица умножения 10×10";

    public string Description => "Вывести таблицу умножения 10×10 с выровненными столбцами.";

    public string[] Requirements => new[]
    {
        "Использовать вложенные циклы for.",
        "Выровнять столбцы.",
        "Заголовки строк/столбцов — не обязательны, но приветствуются."
    };

    public void Run()
    {
        Console.Write("   |");
        for (int j = 1; j <= 10; j++)
            Console.Write($"{j,4}");
        Console.WriteLine();
        Console.WriteLine(new string('-', 44));

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i,2} |");
            for (int j = 1; j <= 10; j++)
                Console.Write($"{i * j,4}");
            Console.WriteLine();
        }
    }
}
