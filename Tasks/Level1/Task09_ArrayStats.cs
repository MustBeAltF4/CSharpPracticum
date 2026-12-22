using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 9. Массивы: min/max/sum/avg.
/// </summary>
public class Task09_ArrayStats : ITask
{
    public string Title => "Массивы: min/max/sum/avg";

    public string Description => "Для массива чисел найти минимум, максимум, сумму и среднее без LINQ.";

    public string[] Requirements => new[]
    {
        "Заполнить массив (например, случайными числами 1–100, размер 20).",
        "Реализовать без LINQ (Min/Max/Sum/Average запрещены).",
        "Оформить 4 отдельных метода.",
        "Пустой массив — обработать (вернуть ошибку или 0, но не падать)."
    };

    public void Run()
    {
        var rnd = new Random();
        int[] arr = new int[20];
        for (int i = 0; i < arr.Length; i++)
            arr[i] = rnd.Next(1, 101);

        Console.WriteLine("Массив: " + string.Join(", ", arr));
        Console.WriteLine($"Min: {FindMin(arr)}");
        Console.WriteLine($"Max: {FindMax(arr)}");
        Console.WriteLine($"Sum: {FindSum(arr)}");
        Console.WriteLine($"Avg: {FindAvg(arr):F2}");
    }

    private static int FindMin(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] < min) min = arr[i];
        return min;
    }

    private static int FindMax(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] > max) max = arr[i];
        return max;
    }

    private static int FindSum(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        int sum = 0;
        foreach (int x in arr) sum += x;
        return sum;
    }

    private static double FindAvg(int[] arr)
    {
        if (arr == null || arr.Length == 0) return 0;
        return (double)FindSum(arr) / arr.Length;
    }
}
