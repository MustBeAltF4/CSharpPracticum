using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 6. Сумма цифр числа (строка + арифметика).
/// </summary>
public class Task06_DigitSum : ITask
{
    public string Title => "Сумма цифр числа";

    public string Description => "Найти сумму цифр введённого числа двумя способами.";

    public string[] Requirements => new[]
    {
        "Способ 1 (строка): ToString() → пройти по символам → int.Parse.",
        "Способ 2 (арифметика): while (n > 0) { sum += n % 10; n /= 10; }.",
        "Оба способа оформить отдельными методами.",
        "Отрицательные числа — брать модуль."
    };

    public void Run()
    {
        Console.Write("Введите целое число: ");
        if (!int.TryParse(Console.ReadLine(), out int n))
        {
            Console.WriteLine("Некорректный ввод.");
            return;
        }

        int sum1 = SumDigitsString(n);
        int sum2 = SumDigitsArithmetic(n);
        Console.WriteLine($"Сумма цифр (строка): {sum1}");
        Console.WriteLine($"Сумма цифр (арифметика): {sum2}");
    }

    /// <summary>
    /// Сумма цифр через строковое представление.
    /// </summary>
    private static int SumDigitsString(int n)
    {
        n = Math.Abs(n);
        int sum = 0;
        foreach (char c in n.ToString())
            sum += int.Parse(c.ToString());
        return sum;
    }

    /// <summary>
    /// Сумма цифр через арифметику.
    /// </summary>
    private static int SumDigitsArithmetic(int n)
    {
        n = Math.Abs(n);
        int sum = 0;
        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }
        return sum;
    }
}
