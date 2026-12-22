using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 46. Git: git stash / stash pop.
/// </summary>
public class Task46_GitStash : ITask
{
    public string Title => "Git: git stash / stash pop";

    public string Description => "Продемонстрировать работу со stash.";

    public string[] Requirements => new[]
    {
        "Внести незакоммиченные изменения, git stash.",
        "git stash list, переключение веток, stash pop.",
        "Сохранить вывод в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Git-задание. См. git-notes.md — секция Task 46.");
        Console.WriteLine("Выполнены: stash, stash list, stash pop.");
    }
}
