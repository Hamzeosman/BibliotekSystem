namespace BibliotekSystem.App;

public class Book : ISearchable
{
    // ISBN kan endast sättas vid skapande (init)
    public string ISBN { get; init; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int PublishedYear { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string isbn, string title, string author, int publishedYear)
    {
        ISBN = isbn;
        Title = title;
        Author = author;
        PublishedYear = publishedYear;
        IsAvailable = true; // Nya böcker är alltid tillgängliga
    }

    public string GetInfo()
    {
        string status = IsAvailable ? "Tillgänglig" : "Utlånad";
        return $"\"{Title}\" av {Author} ({PublishedYear}) - {status} [ISBN: {ISBN}]";
    }

    public bool Matches(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return false;

        searchTerm = searchTerm.ToLower();
        return Title.ToLower().Contains(searchTerm) ||
               Author.ToLower().Contains(searchTerm) ||
               ISBN.ToLower().Contains(searchTerm);
    }
}