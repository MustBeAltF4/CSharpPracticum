using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 19. Свой стек/очередь на массиве.
/// </summary>
public class Task19_MyStackQueue : ITask
{
    public string Title => "Свой стек/очередь на массиве";

    public string Description => "Реализовать MyStack<T> и MyQueue<T> на массиве с авторасширением.";

    public string[] Requirements => new[]
    {
        "Стек: Push, Pop, Peek, Count, IsEmpty.",
        "Очередь: Enqueue, Dequeue, Peek, Count, IsEmpty.",
        "При переполнении — расширять внутренний массив (удвоение).",
        "Pop/Dequeue на пустой коллекции — бросать InvalidOperationException."
    };

    public void Run()
    {
        Console.WriteLine("--- MyStack ---");
        var stack = new MyStack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        Console.WriteLine($"Count={stack.Count}, Peek={stack.Peek()}");
        Console.WriteLine($"Pop={stack.Pop()}, Pop={stack.Pop()}, Count={stack.Count}");

        Console.WriteLine("--- MyQueue ---");
        var queue = new MyQueue<string>();
        queue.Enqueue("a");
        queue.Enqueue("b");
        queue.Enqueue("c");
        Console.WriteLine($"Count={queue.Count}, Peek={queue.Peek()}");
        Console.WriteLine($"Dequeue={queue.Dequeue()}, Dequeue={queue.Dequeue()}, Count={queue.Count}");

        try
        {
            stack.Pop();
            stack.Pop(); // empty
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ожидаемое исключение стека: {ex.Message}");
        }
    }
}

/// <summary>
/// Стек на массиве.
/// </summary>
public class MyStack<T>
{
    private T[] _items = new T[4];
    private int _count;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public void Push(T item)
    {
        if (_count == _items.Length)
            Array.Resize(ref _items, _items.Length * 2);
        _items[_count++] = item;
    }

    public T Pop()
    {
        if (_count == 0)
            throw new InvalidOperationException("Стек пуст");
        return _items[--_count];
    }

    public T Peek()
    {
        if (_count == 0)
            throw new InvalidOperationException("Стек пуст");
        return _items[_count - 1];
    }
}

/// <summary>
/// Очередь на массиве (кольцевой буфер).
/// </summary>
public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head;
    private int _tail;
    private int _count;

    public int Count => _count;
    public bool IsEmpty => _count == 0;

    public void Enqueue(T item)
    {
        if (_count == _items.Length)
        {
            var newArr = new T[_items.Length * 2];
            for (int i = 0; i < _count; i++)
                newArr[i] = _items[(_head + i) % _items.Length];
            _items = newArr;
            _head = 0;
            _tail = _count;
        }
        _items[_tail] = item;
        _tail = (_tail + 1) % _items.Length;
        _count++;
    }

    public T Dequeue()
    {
        if (_count == 0)
            throw new InvalidOperationException("Очередь пуста");
        T item = _items[_head];
        _head = (_head + 1) % _items.Length;
        _count--;
        return item;
    }

    public T Peek()
    {
        if (_count == 0)
            throw new InvalidOperationException("Очередь пуста");
        return _items[_head];
    }
}
