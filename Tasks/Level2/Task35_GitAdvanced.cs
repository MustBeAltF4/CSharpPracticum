using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 35. Git: .gitignore, .editorconfig, PR, Conventional Commits, rebase.
/// </summary>
public class Task35_GitAdvanced : ITask
{
    public string Title => "Git: .gitignore, PR, rebase";

    public string Description => "Пройти продвинутый git-сценарий: gitignore, editorconfig, PR, rebase.";

    public string[] Requirements => new[]
    {
        "Добавить .gitignore и .editorconfig отдельным коммитом.",
        "Создать ветку feature/task-35, 2–3 коммита по Conventional Commits.",
        "Запушить ветку, открыть Pull Request.",
        "Смержить PR.",
        "Ветка feature/rebase-demo, 3 коммита, git rebase -i squash.",
        "Сохранить вывод git log в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Это git-задание. См. git-notes.md и историю репозитория.");
        Console.WriteLine("Выполнены: .gitignore, .editorconfig, ветки, rebase, Conventional Commits.");
    }
}
