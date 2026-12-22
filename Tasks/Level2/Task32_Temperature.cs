using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 32. Свойства с валидацией (Temperature).
/// </summary>
public class Task32_Temperature : ITask
{
    public string Title => "Свойства с валидацией (Temperature)";

    public string Description => "Класс Temperature с валидацией в set.";

    public string[] Requirements => new[]
    {
        "Свойство Celsius с проверкой в set: не ниже −273.15.",
        "При некорректном значении — ArgumentOutOfRangeException.",
        "Вычисляемое свойство Fahrenheit (только get).",
        "Продемонстрировать корректное и некорректное присваивание."
    };

    public void Run()
    {
        var t = new Temperature { Celsius = 25 };
        Console.WriteLine($"Celsius={t.Celsius}, Fahrenheit={t.Fahrenheit:F1}");

        t.Celsius = 0;
        Console.WriteLine($"Celsius={t.Celsius}, Fahrenheit={t.Fahrenheit:F1}");

        try
        {
            t.Celsius = -300;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ожидаемое исключение: {ex.Message}");
        }
    }
}

public class Temperature
{
    private double _celsius;

    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value), "Температура не может быть ниже −273.15 °C");
            _celsius = value;
        }
    }

    public double Fahrenheit => _celsius * 9.0 / 5.0 + 32;
}
