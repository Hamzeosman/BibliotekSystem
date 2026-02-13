namespace BibliotekSystem.App;

public class Library
{
    private readonly BookCatalog _bookCatalog;
    private readonly MemberRegistry _memberRegistry;
    private readonly LoanManager _loanManager;

    public Library()
    {
        _bookCatalog = new BookCatalog();
        _memberRegistry = new MemberRegistry();
        _loanManager = new LoanManager();
    }

    // Book operations
    public void AddBook(Book book)
    {
        _bookCatalog.AddBook(book);
    }

    public List<Book> GetAllBooks()
    {
        return _bookCatalog.GetAllBooks();
    }

    public Book? FindBookByISBN(string isbn)
    {
        return _bookCatalog.FindByISBN(isbn);
    }

    public List<Book> SearchBooks(string searchTerm)
    {
        return _bookCatalog.Search(searchTerm);
    }

    public List<Book> SortBooksByTitle()
    {
        return _bookCatalog.SortByTitle();
    }

    public List<Book> SortBooksByYear()
    {
        return _bookCatalog.SortByYear();
    }

    // Member operations
    public void AddMember(Member member)
    {
        _memberRegistry.AddMember(member);
    }

    public List<Member> GetAllMembers()
    {
        return _memberRegistry.GetAllMembers();
    }

    public Member? FindMemberById(string memberId)
    {
        return _memberRegistry.FindById(memberId);
    }

    // Loan operations
    public Loan BorrowBook(string isbn, string memberId)
    {
        var book = FindBookByISBN(isbn);
        if (book == null)
            throw new Exception($"Bok med ISBN {isbn} hittades inte.");

        var member = FindMemberById(memberId);
        if (member == null)
            throw new Exception($"Medlem med ID {memberId} hittades inte.");

        if (!book.IsAvailable)
            throw new Exception($"Boken \"{book.Title}\" är redan utlånad.");

        var loan = _loanManager.CreateLoan(book, member);
        member.AddLoan(loan);
        book.IsAvailable = false;

        return loan;
    }

    public void ReturnBook(string isbn)
    {
        var book = FindBookByISBN(isbn);
        if (book == null)
            throw new Exception($"Bok med ISBN {isbn} hittades inte.");

        var loan = _loanManager.FindActiveLoanByBook(book);
        if (loan == null)
            throw new Exception($"Boken \"{book.Title}\" är inte utlånad.");

        _loanManager.ReturnLoan(loan);
    }

    public List<Loan> GetAllLoans()
    {
        return _loanManager.GetAllLoans();
    }

    public List<Loan> GetActiveLoans()
    {
        return _loanManager.GetActiveLoans();
    }

    public List<Loan> GetOverdueLoans()
    {
        return _loanManager.GetOverdueLoans();
    }

    // Statistics
    public int GetTotalBooks()
    {
        return _bookCatalog.GetTotalCount();
    }

    public int GetBorrowedBooksCount()
    {
        return _loanManager.GetActiveLoansCount();
    }

    public Member? GetMostActiveBorrower()
    {
        var members = _memberRegistry.GetAllMembers();
        if (members.Count == 0)
            return null;

        return members
            .OrderByDescending(m => m.Loans.Count(l => !l.IsReturned))
            .FirstOrDefault();
    }
}