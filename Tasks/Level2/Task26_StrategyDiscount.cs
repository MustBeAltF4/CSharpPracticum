using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 26. Паттерн «Стратегия» (скидки).
/// </summary>
public class Task26_StrategyDiscount : ITask
{
    public string Title => "Паттерн «Стратегия» (скидки)";

    public string Description => "Реализовать калькулятор скидок через паттерн Стратегия.";

    public string[] Requirements => new[]
    {
        "Интерфейс IDiscountStrategy с методом Apply(decimal price).",
        "Реализации: NoDiscount, VipDiscount (10%), PromoDiscount (20%).",
        "Класс PriceCalculator, принимающий стратегию в конструкторе.",
        "Продемонстрировать расчёт цены с каждой стратегией."
    };

    public void Run()
    {
        decimal price = 1000m;
        IDiscountStrategy[] strategies =
        {
            new NoDiscount(),
            new VipDiscount(),
            new PromoDiscount()
        };

        foreach (var s in strategies)
        {
            var calc = new PriceCalculator(s);
            Console.WriteLine($"{s.GetType().Name}: {price} → {calc.Calculate(price)}");
        }
    }
}

public interface IDiscountStrategy
{
    decimal Apply(decimal price);
}

public class NoDiscount : IDiscountStrategy
{
    public decimal Apply(decimal price) => price;
}

public class VipDiscount : IDiscountStrategy
{
    public decimal Apply(decimal price) => price * 0.9m;
}

public class PromoDiscount : IDiscountStrategy
{
    public decimal Apply(decimal price) => price * 0.8m;
}

public class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;
    public PriceCalculator(IDiscountStrategy strategy) => _strategy = strategy;
    public decimal Calculate(decimal price) => _strategy.Apply(price);
}
