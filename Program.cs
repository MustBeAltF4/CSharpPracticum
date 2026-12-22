using CSharpPracticum.Menu;

namespace CSharpPracticum;

/// <summary>
/// Точка входа в приложение Практикум по C#.
/// </summary>
public static class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var menu = new MenuRunner();
        menu.Run();
    }
}
