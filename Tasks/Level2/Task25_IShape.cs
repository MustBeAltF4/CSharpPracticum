using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 25. Интерфейс IShape + сортировка фигур.
/// </summary>
public class Task25_IShape : ITask
{
    public string Title => "Интерфейс IShape + сортировка фигур";

    public string Description => "Реализовать интерфейс фигур и отсортировать их по площади.";

    public string[] Requirements => new[]
    {
        "IShape с методами Area() и Perimeter().",
        "Классы Circle, Rectangle, Triangle — реализуют IShape.",
        "Создать List<IShape> из 5+ фигур.",
        "Отсортировать по площади.",
        "Вывести фигуры с площадями до и после сортировки."
    };

    public void Run()
    {
        var shapes = new List<IShape>
        {
            new Circle(5),
            new Rectangle(4, 6),
            new Triangle(3, 4, 5),
            new Circle(2),
            new Rectangle(10, 1),
            new Triangle(5, 5, 6)
        };

        Console.WriteLine("До сортировки:");
        foreach (var s in shapes)
            Console.WriteLine($"  {s.GetType().Name}: Area={s.Area():F2}, Perimeter={s.Perimeter():F2}");

        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));

        Console.WriteLine("После сортировки по площади:");
        foreach (var s in shapes)
            Console.WriteLine($"  {s.GetType().Name}: Area={s.Area():F2}");
    }
}

public interface IShape
{
    double Area();
    double Perimeter();
}

public class Circle : IShape
{
    public double Radius { get; }
    public Circle(double r) => Radius = r;
    public double Area() => Math.PI * Radius * Radius;
    public double Perimeter() => 2 * Math.PI * Radius;
}

public class Rectangle : IShape
{
    public double Width { get; }
    public double Height { get; }
    public Rectangle(double w, double h) { Width = w; Height = h; }
    public double Area() => Width * Height;
    public double Perimeter() => 2 * (Width + Height);
}

public class Triangle : IShape
{
    public double A { get; }
    public double B { get; }
    public double C { get; }
    public Triangle(double a, double b, double c) { A = a; B = b; C = c; }
    public double Perimeter() => A + B + C;
    public double Area()
    {
        double s = Perimeter() / 2;
        return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    }
}
