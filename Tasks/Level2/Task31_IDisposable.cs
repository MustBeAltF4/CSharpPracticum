using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 31. IDisposable + using.
/// </summary>
public class Task31_IDisposable : ITask
{
    public string Title => "IDisposable + using";

    public string Description => "Реализовать IDisposable для класса, работающего с файлом.";

    public string[] Requirements => new[]
    {
        "Класс FileWriter с полем StreamWriter.",
        "Реализовать Dispose() (закрыть StreamWriter).",
        "Продемонстрировать использование через using.",
        "Дополнительно: using-декларация (using var)."
    };

    public void Run()
    {
        string path = Path.Combine(Path.GetTempPath(), "practicum_test.txt");

        using (var writer = new FileWriter(path))
        {
            writer.WriteLine("Строка через using-блок");
        }

        using var writer2 = new FileWriter(path, append: true);
        writer2.WriteLine("Строка через using var");

        Console.WriteLine($"Файл записан: {path}");
        Console.WriteLine(File.ReadAllText(path));
        File.Delete(path);
    }
}

public class FileWriter : IDisposable
{
    private StreamWriter? _writer;
    private bool _disposed;

    public FileWriter(string path, bool append = false)
    {
        _writer = new StreamWriter(path, append);
    }

    public void WriteLine(string text)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(FileWriter));
        _writer!.WriteLine(text);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _writer?.Dispose();
        _writer = null;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
