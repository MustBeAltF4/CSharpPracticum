using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>
/// Меню одного уровня заданий.
/// </summary>
public class LevelMenu
{
    private readonly string _levelName;
    private readonly IReadOnlyList<ITask> _tasks;

    public LevelMenu(string levelName, IReadOnlyList<ITask> tasks)
    {
        _levelName = levelName;
        _tasks = tasks;
    }

    /// <summary>
    /// Запуск меню уровня. Возвращает true, если нужно вернуться в главное меню.
    /// </summary>
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"--- {_levelName} ---");
            for (int i = 0; i < _tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_tasks[i].Title}");
            }
            Console.WriteLine($"{_tasks.Count + 1}. Назад");
            Console.WriteLine();
            Console.Write("Выберите задание: ");

            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                continue;

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Некорректный ввод. Нажмите Enter...");
                Console.ReadLine();
                continue;
            }

            if (choice == _tasks.Count + 1)
                return;

            if (choice < 1 || choice > _tasks.Count)
            {
                Console.WriteLine("Нет такого задания. Нажмите Enter...");
                Console.ReadLine();
                continue;
            }

            var task = _tasks[choice - 1];
            Console.Clear();
            ConsoleHelper.PrintTaskHeader(task);
            try
            {
                task.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при выполнении задания: {ex.Message}");
            }
            ConsoleHelper.Pause();
        }
    }
}
