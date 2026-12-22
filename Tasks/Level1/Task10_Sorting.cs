using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 10. Сортировка пузырьком + вставками.
/// </summary>
public class Task10_Sorting : ITask
{
    public string Title => "Сортировка пузырьком + вставками";

    public string Description => "Отсортировать массив двумя алгоритмами и замерить время.";

    public string[] Requirements => new[]
    {
        "Реализовать BubbleSort и InsertionSort отдельными методами.",
        "Оба — без LINQ и Array.Sort.",
        "Замерить время каждого через Stopwatch на массиве 10 000 элементов.",
        "Вывести оба времени."
    };

    public void Run()
    {
        const int size = 10_000;
        var rnd = new Random(42);
        int[] original = new int[size];
        for (int i = 0; i < size; i++)
            original[i] = rnd.Next(0, 100_000);

        int[] a1 = (int[])original.Clone();
        int[] a2 = (int[])original.Clone();

        var sw = Stopwatch.StartNew();
        BubbleSort(a1);
        sw.Stop();
        long bubbleMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"BubbleSort: {bubbleMs} мс");

        sw.Restart();
        InsertionSort(a2);
        sw.Stop();
        long insertMs = sw.ElapsedMilliseconds;
        Console.WriteLine($"InsertionSort: {insertMs} мс");

        bool same = true;
        for (int i = 0; i < size; i++)
        {
            if (a1[i] != a2[i]) { same = false; break; }
        }
        Console.WriteLine($"Массивы отсортированы одинаково: {same}");
        Console.WriteLine($"Первые 10 элементов: {string.Join(", ", a1.Take(10))}");
    }

    private static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
            }
        }
    }

    private static void InsertionSort(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            int key = arr[i];
            int j = i - 1;
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = key;
        }
    }
}
