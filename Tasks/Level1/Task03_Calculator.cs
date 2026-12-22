using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 3. Калькулятор с обработкой деления на ноль.
/// </summary>
public class Task03_Calculator : ITask
{
    public string Title => "Калькулятор с делением на ноль";

    public string Description => "Принимать два числа и оператор (+ - * /), выводить результат. Обработать деление на ноль.";

    public string[] Requirements => new[]
    {
        "Оператор обрабатывать через switch.",
        "При делении на ноль — вывести сообщение об ошибке, не ронять приложение.",
        "Некорректный оператор — вывести «Неизвестная операция».",
        "Ввод чисел — через double.Parse или TryParse."
    };

    public void Run()
    {
        Console.Write("Введите первое число: ");
        if (!double.TryParse(Console.ReadLine(), out double a))
        {
            Console.WriteLine("Некорректное число.");
            return;
        }

        Console.Write("Введите оператор (+ - * /): ");
        string? op = Console.ReadLine()?.Trim();

        Console.Write("Введите второе число: ");
        if (!double.TryParse(Console.ReadLine(), out double b))
        {
            Console.WriteLine("Некорректное число.");
            return;
        }

        switch (op)
        {
            case "+":
                Console.WriteLine($"Результат: {a + b}");
                break;
            case "-":
                Console.WriteLine($"Результат: {a - b}");
                break;
            case "*":
                Console.WriteLine($"Результат: {a * b}");
                break;
            case "/":
                if (b == 0)
                    Console.WriteLine("Ошибка: деление на ноль!");
                else
                    Console.WriteLine($"Результат: {a / b}");
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }
}
