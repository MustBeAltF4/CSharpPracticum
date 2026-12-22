using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 45. Мини-проект «Библиотека» + юнит-тесты.
/// </summary>
public class Task45_LibraryTests : ITask
{
    public string Title => "Мини-проект «Библиотека» + тесты";

    public string Description => "Классы библиотеки + самопроверка ключевых сценариев.";

    public string[] Requirements => new[]
    {
        "Классы: Book, Reader, Library (выдача/возврат).",
        "Лимит: не больше 3 книг на читателя.",
        "Исключения: книгу уже выдали, лимит превышен.",
        "5+ тестов на ключевые сценарии."
    };

    public void Run()
    {
        int passed = 0, failed = 0;

        void Assert(bool condition, string name)
        {
            if (condition) { Console.WriteLine($"  PASS: {name}"); passed++; }
            else { Console.WriteLine($"  FAIL: {name}"); failed++; }
        }

        // Test 1: выдача книги
        {
            var lib = new Library();
            var book = lib.AddBook("Война и мир", "Толстой");
            var reader = lib.AddReader("Иван");
            lib.Borrow(reader.Name, book.Title);
            Assert(!book.IsAvailable && reader.BorrowedBooks.Count == 1, "Выдача книги");
        }

        // Test 2: возврат
        {
            var lib = new Library();
            var book = lib.AddBook("1984", "Оруэлл");
            var reader = lib.AddReader("Мария");
            lib.Borrow(reader.Name, book.Title);
            lib.Return(reader.Name, book.Title);
            Assert(book.IsAvailable && reader.BorrowedBooks.Count == 0, "Возврат книги");
        }

        // Test 3: лимит 3 книги
        {
            var lib = new Library();
            var reader = lib.AddReader("Пётр");
            lib.AddBook("A", "Author");
            lib.AddBook("B", "Author");
            lib.AddBook("C", "Author");
            lib.AddBook("D", "Author");
            lib.Borrow(reader.Name, "A");
            lib.Borrow(reader.Name, "B");
            lib.Borrow(reader.Name, "C");
            bool threw = false;
            try { lib.Borrow(reader.Name, "D"); }
            catch (InvalidOperationException) { threw = true; }
            Assert(threw, "Лимит 3 книги");
        }

        // Test 4: книга уже выдана
        {
            var lib = new Library();
            lib.AddBook("X", "Author");
            lib.AddReader("A");
            lib.AddReader("B");
            lib.Borrow("A", "X");
            bool threw = false;
            try { lib.Borrow("B", "X"); }
            catch (InvalidOperationException) { threw = true; }
            Assert(threw, "Книга уже выдана");
        }

        // Test 5: возврат чужой книги
        {
            var lib = new Library();
            lib.AddBook("Y", "Author");
            lib.AddReader("A");
            lib.AddReader("B");
            lib.Borrow("A", "Y");
            bool threw = false;
            try { lib.Return("B", "Y"); }
            catch (InvalidOperationException) { threw = true; }
            Assert(threw, "Возврат чужой книги");
        }

        Console.WriteLine($"\nИтого: {passed} passed, {failed} failed");
    }
}

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public bool IsAvailable { get; set; } = true;

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
}

public class Reader
{
    public string Name { get; }
    public List<Book> BorrowedBooks { get; } = new();

    public Reader(string name) => Name = name;
}

public class Library
{
    private readonly List<Book> _books = new();
    private readonly List<Reader> _readers = new();
    private const int MaxBooks = 3;

    public Book AddBook(string title, string author)
    {
        var book = new Book(title, author);
        _books.Add(book);
        return book;
    }

    public Reader AddReader(string name)
    {
        var reader = new Reader(name);
        _readers.Add(reader);
        return reader;
    }

    public void Borrow(string readerName, string bookTitle)
    {
        var reader = _readers.FirstOrDefault(r => r.Name == readerName)
            ?? throw new InvalidOperationException("Читатель не найден");
        var book = _books.FirstOrDefault(b => b.Title == bookTitle)
            ?? throw new InvalidOperationException("Книга не найдена");

        if (!book.IsAvailable)
            throw new InvalidOperationException("Книга уже выдана");
        if (reader.BorrowedBooks.Count >= MaxBooks)
            throw new InvalidOperationException("Лимит книг превышен");

        book.IsAvailable = false;
        reader.BorrowedBooks.Add(book);
    }

    public void Return(string readerName, string bookTitle)
    {
        var reader = _readers.FirstOrDefault(r => r.Name == readerName)
            ?? throw new InvalidOperationException("Читатель не найден");
        var book = reader.BorrowedBooks.FirstOrDefault(b => b.Title == bookTitle)
            ?? throw new InvalidOperationException("У читателя нет этой книги");

        book.IsAvailable = true;
        reader.BorrowedBooks.Remove(book);
    }
}
