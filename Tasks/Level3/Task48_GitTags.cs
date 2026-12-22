using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 48. Git: теги (v1.0.0).
/// </summary>
public class Task48_GitTags : ITask
{
    public string Title => "Git: теги (v1.0.0)";

    public string Description => "Поставить аннотированный тег.";

    public string[] Requirements => new[]
    {
        "git tag -a v1.0.0 -m \"Release v1.0.0\".",
        "git tag и git show v1.0.0.",
        "Сохранить вывод в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Git-задание. См. git-notes.md — секция Task 48.");
    }
}
