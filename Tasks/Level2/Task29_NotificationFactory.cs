using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 29. Паттерн «Фабрика» (уведомления).
/// </summary>
public class Task29_NotificationFactory : ITask
{
    public string Title => "Паттерн «Фабрика» (уведомления)";

    public string Description => "Реализовать фабрику уведомлений.";

    public string[] Requirements => new[]
    {
        "Интерфейс INotification с методом Send(string message).",
        "Реализации: EmailNotification, SmsNotification, PushNotification.",
        "NotificationFactory.Create(NotificationType type).",
        "enum NotificationType { Email, Sms, Push }.",
        "Продемонстрировать создание и отправку через фабрику."
    };

    public void Run()
    {
        foreach (NotificationType type in Enum.GetValues(typeof(NotificationType)))
        {
            var notification = NotificationFactory.Create(type);
            notification.Send($"Тестовое сообщение для {type}");
        }
    }
}

public enum NotificationType { Email, Sms, Push }

public interface INotification
{
    void Send(string message);
}

public class EmailNotification : INotification
{
    public void Send(string message) => Console.WriteLine($"[Email] {message}");
}

public class SmsNotification : INotification
{
    public void Send(string message) => Console.WriteLine($"[SMS] {message}");
}

public class PushNotification : INotification
{
    public void Send(string message) => Console.WriteLine($"[Push] {message}");
}

public static class NotificationFactory
{
    public static INotification Create(NotificationType type) => type switch
    {
        NotificationType.Email => new EmailNotification(),
        NotificationType.Sms => new SmsNotification(),
        NotificationType.Push => new PushNotification(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
