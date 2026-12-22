using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 50. Git: симуляция bisect.
/// </summary>
public class Task50_GitBisect : ITask
{
    public string Title => "Git: симуляция bisect";

    public string Description => "Найти «плохой» коммит через git bisect.";

    public string[] Requirements => new[]
    {
        "Репозиторий с 10+ коммитами, один «плохой».",
        "git bisect start / bad / good, найти коммит.",
        "git bisect reset, сохранить вывод в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Git-задание. См. git-notes.md — секция Task 50.");
    }
}
