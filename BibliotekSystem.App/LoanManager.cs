namespace BibliotekSystem.App;

public class LoanManager
{
    private readonly List<Loan> _loans = new List<Loan>();
    private const int DefaultLoanPeriodDays = 14;

    public Loan CreateLoan(Book book, Member member, int loanPeriodDays = DefaultLoanPeriodDays)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));

        if (member == null)
            throw new ArgumentNullException(nameof(member));

        var loanDate = DateTime.Now;
        var dueDate = loanDate.AddDays(loanPeriodDays);

        var loan = new Loan(book, member, loanDate, dueDate);
        _loans.Add(loan);

        return loan;
    }

    public void ReturnLoan(Loan loan)
    {
        if (loan == null)
            throw new ArgumentNullException(nameof(loan));

        if (loan.IsReturned)
            throw new Exception("Detta lån är redan returnerat.");

        loan.Return();
    }

    public List<Loan> GetAllLoans()
    {
        return new List<Loan>(_loans);
    }

    public List<Loan> GetActiveLoans()
    {
        return _loans.Where(l => !l.IsReturned).ToList();
    }

    public List<Loan> GetOverdueLoans()
    {
        return _loans.Where(l => l.IsOverdue).ToList();
    }

    public Loan? FindActiveLoanByBook(Book book)
    {
        return _loans.FirstOrDefault(l => l.Book.ISBN == book.ISBN && !l.IsReturned);
    }

    public List<Loan> GetLoansByMember(Member member)
    {
        return _loans.Where(l => l.Member.MemberId == member.MemberId).ToList();
    }

    public int GetActiveLoansCount()
    {
        return _loans.Count(l => !l.IsReturned);
    }

    public int GetOverdueLoansCount()
    {
        return _loans.Count(l => l.IsOverdue);
    }
}