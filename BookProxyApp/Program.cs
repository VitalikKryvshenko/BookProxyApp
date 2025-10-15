
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }

    public override string ToString()
    {
        return $"Назва: {Title}, Автор: {Author}";
    }
}

public interface IBookCollection
{
    void AddBook(Book book);
    void RemoveBook(string title);
    List<Book> FindByAuthor(string author);
    void ShowAll();
}

public class BookCollection : IBookCollection
{
    private List<Book> books = new List<Book>();

    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"✅ Книгу \"{book.Title}\" додано.");
    }

    public void RemoveBook(string title)
    {
        var book = books.Find(b => b.Title == title);
        if (book != null)
        {
            books.Remove(book);
            Console.WriteLine($"❌ Книгу \"{title}\" видалено.");
        }
        else
        {
            Console.WriteLine($"⚠️ Книгу \"{title}\" не знайдено.");
        }
    }

    public List<Book> FindByAuthor(string author)
    {
        return books.FindAll(b => b.Author.ToLower() == author.ToLower());
    }

    public void ShowAll()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("📚 Колекція порожня.");
            return;
        }

        Console.WriteLine("📖 Усі книги:");
        foreach (var book in books)
            Console.WriteLine(book);
    }
}

public class BookCollectionProxy : IBookCollection
{
    private BookCollection realCollection;
    private string userRole;

    public BookCollectionProxy(string userRole)
    {
        this.userRole = userRole;
        realCollection = new BookCollection();
    }

    private bool HasAccess()
    {
        return userRole == "admin";
    }

    public void AddBook(Book book)
    {
        if (HasAccess())
            realCollection.AddBook(book);
        else
            Console.WriteLine("⛔ У вас немає прав для додавання книг.");
    }

    public void RemoveBook(string title)
    {
        if (HasAccess())
            realCollection.RemoveBook(title);
        else
            Console.WriteLine("⛔ У вас немає прав для видалення книг.");
    }

    public List<Book> FindByAuthor(string author)
    {
        Console.WriteLine($"🔍 Пошук книг за автором: {author}");
        return realCollection.FindByAuthor(author);
    }

    public void ShowAll()
    {
        realCollection.ShowAll();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IBookCollection books = new BookCollectionProxy("admin");

        books.AddBook(new Book("Мистецтво війни", "Сунь-Цзи"));
        books.AddBook(new Book("1984", "Джордж Орвелл"));
        books.AddBook(new Book("Кобзар", "Тарас Шевченко"));

        books.ShowAll();

        Console.WriteLine("\nВведіть автора для пошуку:");
        string author = Console.ReadLine();

        var foundBooks = books.FindByAuthor(author);
        if (foundBooks.Count > 0)
        {
            foreach (var b in foundBooks)
                Console.WriteLine($"✅ Знайдено: {b}");
        }
        else
        {
            Console.WriteLine("❌ Книг цього автора не знайдено.");
        }

        Console.WriteLine("\nВведіть назву книги для видалення:");
        string title = Console.ReadLine();
        books.RemoveBook(title);

        books.ShowAll();

        Console.ReadKey();
    }
}
