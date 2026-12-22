namespace CSharpPracticum.Common;

/// <summary>
/// Контракт для всех заданий практикума.
/// </summary>
public interface ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    string Title { get; }

    /// <summary>
    /// Описание задания.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Список требований.
    /// </summary>
    string[] Requirements { get; }

    /// <summary>
    /// Запуск решения задания.
    /// </summary>
    void Run();
}
