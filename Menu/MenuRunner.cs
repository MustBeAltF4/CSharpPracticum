using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using CSharpPracticum.Tasks.Level2;
using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Menu;

/// <summary>
/// Главный раннер меню практикума.
/// </summary>
public class MenuRunner
{
    private readonly LevelMenu _level1;
    private readonly LevelMenu _level2;
    private readonly LevelMenu _level3;

    public MenuRunner()
    {
        _level1 = new LevelMenu("Уровень 1: Базовый", CreateLevel1Tasks());
        _level2 = new LevelMenu("Уровень 2: Средний", CreateLevel2Tasks());
        _level3 = new LevelMenu("Уровень 3: Продвинутый", CreateLevel3Tasks());
    }

    /// <summary>
    /// Запуск главного меню.
    /// </summary>
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Выход");
            Console.WriteLine();
            Console.Write("Выберите уровень: ");

            var input = Console.ReadLine()?.Trim().ToLowerInvariant();
            switch (input)
            {
                case "1":
                    _level1.Run();
                    break;
                case "2":
                    _level2.Run();
                    break;
                case "3":
                    _level3.Run();
                    break;
                case "4":
                case "0":
                case "q":
                case "exit":
                    Console.WriteLine("До свидания!");
                    return;
                default:
                    Console.WriteLine("Некорректный выбор. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private static IReadOnlyList<ITask> CreateLevel1Tasks()
    {
        return new ITask[]
        {
            new Task01_HelloWorld(),
            new Task02_Primitives(),
            new Task03_Calculator(),
            new Task04_EvenOdd(),
            new Task05_MultiplicationTable(),
            new Task06_DigitSum(),
            new Task07_StringReverse(),
            new Task08_FizzBuzz(),
            new Task09_ArrayStats(),
            new Task10_Sorting(),
            new Task11_MatrixDiagonal(),
            new Task12_Palindrome(),
            new Task13_WordCounter(),
            new Task14_AgeCalculator(),
            new Task15_GitBasics()
        };
    }

    private static IReadOnlyList<ITask> CreateLevel2Tasks()
    {
        return new ITask[]
        {
            new Task16_StringExtensions(),
            new Task17_StringBuilderBenchmark(),
            new Task18_TryParseVsCatch(),
            new Task19_MyStackQueue(),
            new Task20_Generics(),
            new Task21_EnumDays(),
            new Task22_ParamsOverload(),
            new Task23_Nullable(),
            new Task24_AnimalHierarchy(),
            new Task25_IShape(),
            new Task26_StrategyDiscount(),
            new Task27_StudentComparable(),
            new Task28_PointEquals(),
            new Task29_NotificationFactory(),
            new Task30_BankAccount(),
            new Task31_IDisposable(),
            new Task32_Temperature(),
            new Task33_LinqEmployees(),
            new Task34_LinqWordGroups(),
            new Task35_GitAdvanced()
        };
    }

    private static IReadOnlyList<ITask> CreateLevel3Tasks()
    {
        return new ITask[]
        {
            new Task36_Duplicates(),
            new Task37_FibonacciMemo(),
            new Task38_ListVsLinkedList(),
            new Task39_YieldEven(),
            new Task40_AsyncAwait(),
            new Task41_TaskWhenAll(),
            new Task42_CancellationToken(),
            new Task43_ExceptionOrder(),
            new Task44_TodoList(),
            new Task45_LibraryTests(),
            new Task46_GitStash(),
            new Task47_GitRebase(),
            new Task48_GitTags(),
            new Task49_GitReflog(),
            new Task50_GitBisect()
        };
    }
}
