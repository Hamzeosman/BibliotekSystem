namespace BibliotekSystem.App;

public class Loan
{
    public Book Book { get; init; }
    public Member Member { get; init; }
    public DateTime LoanDate { get; init; }
    public DateTime DueDate { get; init; }
    public DateTime? ReturnDate { get; set; }

    public bool IsOverdue => !IsReturned && DateTime.Now > DueDate;
    public bool IsReturned => ReturnDate.HasValue;

    public Loan(Book book, Member member, DateTime loanDate, DateTime dueDate)
    {
        Book = book;
        Member = member;
        LoanDate = loanDate;
        DueDate = dueDate;
        ReturnDate = null;
    }

    public void Return()
    {
        ReturnDate = DateTime.Now;
        Book.IsAvailable = true;
    }
}