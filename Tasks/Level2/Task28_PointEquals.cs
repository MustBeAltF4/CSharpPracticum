using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 28. Equals / GetHashCode для Point.
/// </summary>
public class Task28_PointEquals : ITask
{
    public string Title => "Equals / GetHashCode для Point";

    public string Description => "Переопределить Equals и GetHashCode для класса Point(x, y).";

    public string[] Requirements => new[]
    {
        "Переопределить Equals(object) и GetHashCode().",
        "Реализовать IEquatable<Point>.",
        "Проверить: две точки с одинаковыми координатами равны.",
        "Проверить в HashSet<Point>: добавление дубликата не увеличивает Count."
    };

    public void Run()
    {
        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);
        var p3 = new Point(3, 4);

        Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
        Console.WriteLine($"p1 == p2 (через Equals) = {p1.Equals((object)p2)}");
        Console.WriteLine($"p1.Equals(p3) = {p1.Equals(p3)}");

        var set = new HashSet<Point> { p1, p2, p3 };
        Console.WriteLine($"HashSet Count (ожидаем 2): {set.Count}");
    }
}

public class Point : IEquatable<Point>
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y) { X = x; Y = y; }

    public bool Equals(Point? other)
    {
        if (other is null) return false;
        return X == other.X && Y == other.Y;
    }

    public override bool Equals(object? obj) => Equals(obj as Point);

    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X}, {Y})";
}
