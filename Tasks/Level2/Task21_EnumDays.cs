using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 21. enum дни недели.
/// </summary>
public class Task21_EnumDays : ITask
{
    public string Title => "enum дни недели";

    public string Description => "Описать дни недели через enum и определить тип дня.";

    public string[] Requirements => new[]
    {
        "enum DayOfWeek { Monday, ..., Sunday }.",
        "Метод IsWeekend(DayOfWeek day) — true для субботы и воскресенья.",
        "Метод GetRussianName(DayOfWeek day) — возвращает название на русском.",
        "Продемонстрировать на всех 7 днях."
    };

    // Используем свой enum, чтобы не конфликтовать с System.DayOfWeek
    public enum MyDayOfWeek
    {
        Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
    }

    public void Run()
    {
        foreach (MyDayOfWeek day in Enum.GetValues(typeof(MyDayOfWeek)))
        {
            Console.WriteLine($"{GetRussianName(day)} — выходной: {IsWeekend(day)}");
        }
    }

    public static bool IsWeekend(MyDayOfWeek day) =>
        day == MyDayOfWeek.Saturday || day == MyDayOfWeek.Sunday;

    public static string GetRussianName(MyDayOfWeek day) => day switch
    {
        MyDayOfWeek.Monday => "Понедельник",
        MyDayOfWeek.Tuesday => "Вторник",
        MyDayOfWeek.Wednesday => "Среда",
        MyDayOfWeek.Thursday => "Четверг",
        MyDayOfWeek.Friday => "Пятница",
        MyDayOfWeek.Saturday => "Суббота",
        MyDayOfWeek.Sunday => "Воскресенье",
        _ => day.ToString()
    };
}
