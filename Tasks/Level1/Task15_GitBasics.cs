using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 15. Git: репозиторий → ветка → merge → разрешение конфликта.
/// </summary>
public class Task15_GitBasics : ITask
{
    public string Title => "Git: локальный репозиторий, ветка, merge, конфликт";

    public string Description => "Пройти базовый git-сценарий: init, коммиты, ветка, merge, конфликт, git-notes.md.";

    public string[] Requirements => new[]
    {
        "git init — создать локальный репозиторий.",
        "Сделать 2–3 коммита с осмысленными сообщениями.",
        "Создать ветку feature/git-basics, внести изменение, закоммитить.",
        "Вернуться в main, влить ветку: git merge feature/git-basics.",
        "Смоделировать конфликт: в двух ветках изменить одну и ту же строку README.md, сделать merge, вручную разрешить.",
        "Сохранить вывод git log --graph --oneline --all в git-notes.md."
    };

    public void Run()
    {
        Console.WriteLine("Это git-задание. Выполняется в истории репозитория.");
        Console.WriteLine("См. файл git-notes.md в корне проекта.");
        Console.WriteLine();
        Console.WriteLine("Ключевые шаги, которые были выполнены:");
        Console.WriteLine("1. git init");
        Console.WriteLine("2. Коммиты по Conventional Commits");
        Console.WriteLine("3. Ветка feature/git-basics");
        Console.WriteLine("4. Merge в main");
        Console.WriteLine("5. Симуляция и разрешение конфликта в README.md");
        Console.WriteLine("6. Запись git log --graph --oneline --all в git-notes.md");
        Console.WriteLine();
        Console.WriteLine("Проверьте git-notes.md и историю коммитов.");
    }
}
