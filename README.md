# Практикум по C#

Консольное приложение с меню для выполнения 50 заданий по C# (3 уровня сложности).

## Запуск

```bash
dotnet restore
dotnet build
dotnet run
```

Требуется .NET 8 SDK.

## Структура

```
CSharpPracticum/
├─ Program.cs
├─ Menu/
│  ├─ MenuRunner.cs
│  └─ LevelMenu.cs
├─ Tasks/
│  ├─ Level1/   (задания 1–15)
│  ├─ Level2/   (задания 16–35)
│  └─ Level3/   (задания 36–50)
├─ Common/
│  ├─ ITask.cs
│  └─ ConsoleHelper.cs
├─ git-notes.md
├─ .gitignore
├─ .editorconfig
└─ README.md
```

## Статус заданий

| Уровень | Задания | Статус |
|---------|---------|--------|
| 1 — Базовый | 1–15 | Выполнено |
| 2 — Средний | 16–35 | Выполнено |
| 3 — Продвинутый | 36–50 | Выполнено |

## Заметки по уровням

- **Уровень 1**: основы синтаксиса, циклы, массивы, строки, простые алгоритмы, базовый Git.
- **Уровень 2**: расширения, обобщения, ООП, паттерны (Стратегия, Фабрика), LINQ, IDisposable, Comparable.
- **Уровень 3**: коллекции, async/await, CancellationToken, yield, JSON-проекты, Git (stash, rebase, tags, reflog, bisect).

## Git

См. `git-notes.md` для выводов ключевых git-команд по заданиям 15, 35, 46–50.
