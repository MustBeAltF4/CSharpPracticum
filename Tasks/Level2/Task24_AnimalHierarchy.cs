using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 24. ООП: Animal → Dog/Cat/Bird.
/// </summary>
public class Task24_AnimalHierarchy : ITask
{
    public string Title => "ООП: Animal → Dog/Cat/Bird";

    public string Description => "Построить иерархию животных с полиморфизмом.";

    public string[] Requirements => new[]
    {
        "Абстрактный класс Animal: Name, MakeSound(), ToString().",
        "Классы Dog, Cat, Bird — наследники.",
        "Bird дополнительно имеет метод Fly().",
        "Продемонстрировать полиморфизм: List<Animal>, вызов MakeSound()."
    };

    public void Run()
    {
        var animals = new List<Animal>
        {
            new Dog("Бобик"),
            new Cat("Мурка"),
            new Bird("Кеша")
        };

        foreach (var a in animals)
        {
            Console.WriteLine(a);
            a.MakeSound();
            if (a is Bird bird)
                bird.Fly();
            Console.WriteLine();
        }
    }
}

public abstract class Animal
{
    public string Name { get; }

    protected Animal(string name) => Name = name;

    public abstract void MakeSound();

    public override string ToString() => $"{GetType().Name}: {Name}";
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override void MakeSound() => Console.WriteLine($"{Name}: Гав-гав!");
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override void MakeSound() => Console.WriteLine($"{Name}: Мяу!");
}

public class Bird : Animal
{
    public Bird(string name) : base(name) { }
    public override void MakeSound() => Console.WriteLine($"{Name}: Чирик-чирик!");
    public void Fly() => Console.WriteLine($"{Name} летит!");
}
