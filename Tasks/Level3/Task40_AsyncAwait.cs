using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 40. async/await + обработка исключений.
/// </summary>
public class Task40_AsyncAwait : ITask
{
    public string Title => "async/await + обработка исключений";

    public string Description => "Асинхронный метод с эмуляцией «скачивания» и обработкой ошибок.";

    public string[] Requirements => new[]
    {
        "async Task<string> DownloadAsync(string url) — внутри Task.Delay(1000).",
        "Если url пустой — бросить ArgumentException.",
        "Вызвать через await внутри try/catch.",
        "Продемонстрировать успешный и ошибочный вызов."
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private static async Task RunAsync()
    {
        try
        {
            string result = await DownloadAsync("https://example.com");
            Console.WriteLine($"Успех: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            string result = await DownloadAsync("");
            Console.WriteLine($"Успех: {result}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
        }
    }

    private static async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL не может быть пустым", nameof(url));

        await Task.Delay(500);
        return $"Скачано: {url}";
    }
}
