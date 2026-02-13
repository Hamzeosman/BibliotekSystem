namespace BibliotekSystem.App;

public class BookCatalog
{
    private readonly List<Book> _books = new List<Book>();

    public void AddBook(Book book)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));

        if (_books.Any(b => b.ISBN == book.ISBN))
            throw new Exception($"En bok med ISBN {book.ISBN} finns redan i katalogen.");

        _books.Add(book);
    }

    public List<Book> GetAllBooks()
    {
        return new List<Book>(_books);
    }

    public Book? FindByISBN(string isbn)
    {
        return _books.FirstOrDefault(b => b.ISBN == isbn);
    }

    public List<Book> Search(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<Book>();

        return _books.Where(b => b.Matches(searchTerm)).ToList();
    }

    public List<Book> SortByTitle()
    {
        return _books.OrderBy(b => b.Title).ToList();
    }

    public List<Book> SortByYear()
    {
        return _books.OrderBy(b => b.PublishedYear).ToList();
    }

    public int GetTotalCount()
    {
        return _books.Count;
    }

    public int GetAvailableCount()
    {
        return _books.Count(b => b.IsAvailable);
    }
}