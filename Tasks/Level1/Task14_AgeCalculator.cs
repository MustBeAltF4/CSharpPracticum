using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 14. Возраст по дате рождения.
/// </summary>
public class Task14_AgeCalculator : ITask
{
    public string Title => "Возраст по дате рождения";

    public string Description => "По дате рождения вычислить точный возраст в годах, месяцах и днях.";

    public string[] Requirements => new[]
    {
        "Ввод даты через DateTime.TryParse (или TryParseExact).",
        "Учесть, что день рождения в этом году мог ещё не наступить.",
        "Вывести «X лет, Y месяцев, Z дней».",
        "Некорректная дата — сообщение об ошибке, не падать."
    };

    public void Run()
    {
        Console.Write("Введите дату рождения (дд.мм.гггг или yyyy-MM-dd): ");
        string? input = Console.ReadLine();
        if (!DateTime.TryParse(input, out DateTime birth) || birth > DateTime.Today)
        {
            Console.WriteLine("Некорректная дата рождения.");
            return;
        }

        var (years, months, days) = CalculateAge(birth, DateTime.Today);
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
    }

    private static (int years, int months, int days) CalculateAge(DateTime birth, DateTime today)
    {
        int years = today.Year - birth.Year;
        int months = today.Month - birth.Month;
        int days = today.Day - birth.Day;

        if (days < 0)
        {
            months--;
            var prevMonth = today.AddMonths(-1);
            days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return (years, months, days);
    }
}
