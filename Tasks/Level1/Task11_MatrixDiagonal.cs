using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 11. Диагональ матрицы N×N.
/// </summary>
public class Task11_MatrixDiagonal : ITask
{
    public string Title => "Диагональ матрицы N×N";

    public string Description => "Найти сумму элементов главной диагонали матрицы N×N.";

    public string[] Requirements => new[]
    {
        "Размер N вводится пользователем (минимум 2).",
        "Матрица заполняется случайными числами.",
        "Сумма считается без LINQ, в одном цикле for.",
        "Вывести саму матрицу и сумму."
    };

    public void Run()
    {
        Console.Write("Введите N (минимум 2): ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 2)
        {
            Console.WriteLine("N должно быть >= 2. Используем N=3.");
            n = 3;
        }

        var rnd = new Random();
        int[,] matrix = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = rnd.Next(1, 100);

        Console.WriteLine("Матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{matrix[i, j],4}");
            Console.WriteLine();
        }

        int sum = 0;
        for (int i = 0; i < n; i++)
            sum += matrix[i, i];

        Console.WriteLine($"Сумма главной диагонали: {sum}");
    }
}
