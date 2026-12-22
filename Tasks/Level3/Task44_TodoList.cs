using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 44. Мини-проект «Todo List» (классы + JSON).
/// </summary>
public class Task44_TodoList : ITask
{
    public string Title => "Мини-проект «Todo List» + JSON";

    public string Description => "Консольное приложение для списка задач с сохранением в JSON.";

    public string[] Requirements => new[]
    {
        "Классы: TaskItem, TaskRepository (CRUD), TaskService.",
        "CRUD: добавить, вывести все, отметить выполненной, удалить.",
        "Сохранение/загрузка через System.Text.Json (tasks.json).",
        "Меню с выбором действий.",
        "Обработка ошибок."
    };

    public void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "practicum_tasks.json");
        var repo = new TaskRepository(path);
        var service = new TaskService(repo);

        // Демо-сценарий без интерактивного меню (чтобы не блокировать)
        service.Add("Купить молоко");
        service.Add("Написать код");
        service.Add("Сдать практикум");
        Console.WriteLine("Задачи после добавления:");
        service.PrintAll();

        service.MarkDone(1);
        Console.WriteLine("\nПосле отметки #1:");
        service.PrintAll();

        service.Delete(2);
        Console.WriteLine("\nПосле удаления #2:");
        service.PrintAll();

        // Перезагрузка
        var repo2 = new TaskRepository(path);
        var service2 = new TaskService(repo2);
        Console.WriteLine("\nПосле перезагрузки из JSON:");
        service2.PrintAll();

        try { File.Delete(path); } catch { }
    }
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}

public class TaskRepository
{
    private readonly string _path;
    private List<TaskItem> _items = new();
    private int _nextId = 1;

    public TaskRepository(string path)
    {
        _path = path;
        Load();
    }

    public IReadOnlyList<TaskItem> GetAll() => _items;

    public TaskItem Add(string title)
    {
        var item = new TaskItem { Id = _nextId++, Title = title, IsDone = false };
        _items.Add(item);
        Save();
        return item;
    }

    public bool MarkDone(int id)
    {
        var item = _items.FirstOrDefault(t => t.Id == id);
        if (item == null) return false;
        item.IsDone = true;
        Save();
        return true;
    }

    public bool Delete(int id)
    {
        var item = _items.FirstOrDefault(t => t.Id == id);
        if (item == null) return false;
        _items.Remove(item);
        Save();
        return true;
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_path)) return;
            string json = File.ReadAllText(_path);
            _items = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
            _nextId = _items.Count > 0 ? _items.Max(t => t.Id) + 1 : 1;
        }
        catch
        {
            _items = new();
        }
    }

    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_path, JsonSerializer.Serialize(_items, options));
    }
}

public class TaskService
{
    private readonly TaskRepository _repo;
    public TaskService(TaskRepository repo) => _repo = repo;

    public void Add(string title) => _repo.Add(title);
    public bool MarkDone(int id) => _repo.MarkDone(id);
    public bool Delete(int id) => _repo.Delete(id);

    public void PrintAll()
    {
        foreach (var t in _repo.GetAll())
            Console.WriteLine($"  [{(t.IsDone ? "x" : " ")}] #{t.Id} {t.Title}");
    }
}
