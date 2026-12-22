using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 47. Git: rebase -i (сквош коммитов).
/// </summary>
public class Task47_GitRebase : ITask
{
    public string Title => "Git: rebase -i (сквош коммитов)";

    public string Description => "Объединить несколько коммитов в один через rebase -i.";

    public string[] Requirements => new[]
    {
        "Ветка feature/squash-demo, 4 маленьких коммита.",
        "git rebase -i HEAD~4, squash.",
        "Показать git log до и после, сохранить в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Git-задание. См. git-notes.md — секция Task 47.");
    }
}
