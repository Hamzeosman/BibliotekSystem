namespace BibliotekSystem.App;

public class Program
{
    public static void Main(string[] args)
    {
        var library = new Library();

        // Lägg till lite testdata
        SeedData(library);

        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=== Bibliotekssystem ===\n");
            Console.WriteLine("1. Visa alla böcker");
            Console.WriteLine("2. Sök bok");
            Console.WriteLine("3. Låna bok");
            Console.WriteLine("4. Returnera bok");
            Console.WriteLine("5. Visa medlemmar");
            Console.WriteLine("6. Statistik");
            Console.WriteLine("0. Avsluta\n");
            Console.Write("Välj: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllBooks(library);
                    break;
                case "2":
                    SearchBooks(library);
                    break;
                case "3":
                    BorrowBook(library);
                    break;
                case "4":
                    ReturnBook(library);
                    break;
                case "5":
                    ShowMembers(library);
                    break;
                case "6":
                    ShowStatistics(library);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("\nTack för att du använde bibliotekssystemet!");
                    break;
                default:
                    Console.WriteLine("\nOgiltigt val, försök igen.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
                Console.ReadKey();
            }
        }
    }

    private static void SeedData(Library library)
    {
        // Lägg till böcker
        library.AddBook(new Book("978-91-0-012345-6", "Sagan om ringen", "J.R.R. Tolkien", 1954));
        library.AddBook(new Book("978-91-0-012346-7", "Hobbiten", "J.R.R. Tolkien", 1937));
        library.AddBook(new Book("978-91-0-012347-8", "Harry Potter och de vises sten", "J.K. Rowling", 1997));
        library.AddBook(new Book("978-91-0-012348-9", "1984", "George Orwell", 1949));
        library.AddBook(new Book("978-91-0-012349-0", "Djurfarmen", "George Orwell", 1945));

        // Lägg till medlemmar
        library.AddMember(new Member("M001", "Anna Andersson", "anna@example.com"));
        library.AddMember(new Member("M002", "Erik Eriksson", "erik@example.com"));
        library.AddMember(new Member("M003", "Lisa Larsson", "lisa@example.com"));
    }

    private static void ShowAllBooks(Library library)
    {
        Console.Clear();
        Console.WriteLine("=== Alla böcker ===\n");

        var books = library.GetAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("Inga böcker finns i biblioteket.");
            return;
        }

        foreach (var book in books)
        {
            Console.WriteLine(book.GetInfo());
        }
    }

    private static void SearchBooks(Library library)
    {
        Console.Clear();
        Console.WriteLine("=== Sök bok ===\n");
        Console.Write("Sökterm (titel, författare eller ISBN): ");
        string? searchTerm = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            Console.WriteLine("Sökterm kan inte vara tom.");
            return;
        }

        var results = library.SearchBooks(searchTerm);

        Console.WriteLine($"\nSökresultat för '{searchTerm}':\n");

        if (results.Count == 0)
        {
            Console.WriteLine("Inga böcker hittades.");
            return;
        }

        for (int i = 0; i < results.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {results[i].GetInfo()}");
        }
    }

    private static void BorrowBook(Library library)
    {
        Console.Clear();
        Console.WriteLine("=== Låna bok ===\n");

        Console.Write("Ange ISBN: ");
        string? isbn = Console.ReadLine();

        Console.Write("Ange medlems-ID: ");
        string? memberId = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(isbn) || string.IsNullOrWhiteSpace(memberId))
        {
            Console.WriteLine("\nISBN och medlems-ID måste anges.");
            return;
        }

        try
        {
            var loan = library.BorrowBook(isbn, memberId);
            Console.WriteLine($"\nBoken \"{loan.Book.Title}\" har lånats ut till {loan.Member.Name}.");
            Console.WriteLine($"Återlämningsdatum: {loan.DueDate:yyyy-MM-dd}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nFel: {ex.Message}");
        }
    }

    private static void ReturnBook(Library library)
    {
        Console.Clear();
        Console.WriteLine("=== Returnera bok ===\n");

        Console.Write("Ange ISBN: ");
        string? isbn = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(isbn))
        {
            Console.WriteLine("\nISBN måste anges.");
            return;
        }

        try
        {
            library.ReturnBook(isbn);
            Console.WriteLine("\nBoken har returnerats.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nFel: {ex.Message}");
        }
    }

    private static void ShowMembers(Library library)
    {
        Console.Clear();
        Console.WriteLine("=== Medlemmar ===\n");

        var members = library.GetAllMembers();

        if (members.Count == 0)
        {
            Console.WriteLine("Inga medlemmar finns registrerade.");
            return;
        }

        foreach (var member in members)
        {
            Console.WriteLine(member.GetInfo());
            Console.WriteLine(new string('-', 50));
        }
    }

    private static void ShowStatistics(Library library)
    {
        Console.Clear();
        Console.WriteLine("=== Statistik ===\n");

        Console.WriteLine($"Totalt antal böcker: {library.GetTotalBooks()}");
        Console.WriteLine($"Antal utlånade böcker: {library.GetBorrowedBooksCount()}");
        Console.WriteLine($"Antal tillgängliga böcker: {library.GetTotalBooks() - library.GetBorrowedBooksCount()}");

        var mostActive = library.GetMostActiveBorrower();
        if (mostActive != null)
        {
            var activeLoans = mostActive.Loans.Count(l => !l.IsReturned);
            Console.WriteLine($"\nMest aktiv låntagare: {mostActive.Name} ({activeLoans} aktiva lån)");
        }
        else
        {
            Console.WriteLine("\nIngen aktiv låntagare ännu.");
        }
    }
}