using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 30. BankAccount + свой Exception.
/// </summary>
public class Task30_BankAccount : ITask
{
    public string Title => "BankAccount + свой Exception";

    public string Description => "Реализовать банковский счёт с InsufficientFundsException.";

    public string[] Requirements => new[]
    {
        "Класс BankAccount с приватным балансом.",
        "Методы Deposit(decimal), Withdraw(decimal).",
        "Свой класс InsufficientFundsException : Exception.",
        "Withdraw бросает исключение, если сумма больше баланса.",
        "Продемонстрировать успешное снятие и попытку снять больше."
    };

    public void Run()
    {
        var account = new BankAccount(1000m);
        Console.WriteLine($"Баланс: {account.Balance}");

        account.Deposit(500m);
        Console.WriteLine($"После депозита 500: {account.Balance}");

        try
        {
            account.Withdraw(200m);
            Console.WriteLine($"После снятия 200: {account.Balance}");
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        try
        {
            account.Withdraw(2000m);
            Console.WriteLine($"После снятия 2000: {account.Balance}");
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            Console.WriteLine($"Баланс не изменился: {account.Balance}");
        }
    }
}

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message) { }
}

public class BankAccount
{
    private decimal _balance;

    public decimal Balance => _balance;

    public BankAccount(decimal initial) => _balance = initial;

    public void Deposit(decimal amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount > _balance)
            throw new InsufficientFundsException($"Недостаточно средств: нужно {amount}, доступно {_balance}");
        _balance -= amount;
    }
}
