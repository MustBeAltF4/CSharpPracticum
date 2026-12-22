using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 49. Git: восстановление через reflog.
/// </summary>
public class Task49_GitReflog : ITask
{
    public string Title => "Git: восстановление через reflog";

    public string Description => "Удалить коммит и восстановить его через reflog.";

    public string[] Requirements => new[]
    {
        "Сделать коммит, git reset --hard HEAD~1.",
        "Найти хеш через git reflog, восстановить.",
        "Сохранить вывод в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Git-задание. См. git-notes.md — секция Task 49.");
    }
}
