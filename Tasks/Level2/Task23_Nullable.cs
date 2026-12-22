using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 23. Nullable-типы, ??, ?..
/// </summary>
public class Task23_Nullable : ITask
{
    public string Title => "Nullable-типы, ??, ?.";

    public string Description => "Продемонстрировать работу с nullable, ??, ?., HasValue.";

    public string[] Requirements => new[]
    {
        "Метод int? FindValue(string key) — возвращает null, если ключа нет.",
        "Использовать ?? для значения по умолчанию.",
        "Использовать ?. для безопасного доступа.",
        "Использовать HasValue / Value с проверкой.",
        "Продемонстрировать на примере с найденным и ненайденным ключом."
    };

    private static readonly Dictionary<string, int> _data = new()
    {
        ["apple"] = 10,
        ["banana"] = 20
    };

    public void Run()
    {
        Demo("apple");
        Demo("orange");
        Demo("banana");
    }

    private static void Demo(string key)
    {
        int? found = FindValue(key);
        int valueOrDefault = found ?? -1;
        Console.WriteLine($"Ключ «{key}»: FindValue={found}, ?? = {valueOrDefault}");

        if (found.HasValue)
            Console.WriteLine($"  HasValue=true, Value={found.Value}");
        else
            Console.WriteLine("  HasValue=false");

        // ?. на nullable-ссылочном
        string? maybeNull = key == "orange" ? null : key;
        Console.WriteLine($"  ?.Length = {maybeNull?.Length}");
        Console.WriteLine();
    }

    private static int? FindValue(string key)
    {
        if (_data.TryGetValue(key, out int v))
            return v;
        return null;
    }
}
