namespace BibliotekSystem.App;

public class Member : ISearchable
{
    public string MemberId { get; init; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DateTime MemberSince { get; init; }

    private List<Loan> _loans = new List<Loan>();
    public IReadOnlyList<Loan> Loans => _loans.AsReadOnly();

    public Member(string memberId, string name, string email)
    {
        MemberId = memberId;
        Name = name;
        Email = email;
        MemberSince = DateTime.Now;
    }

    public void AddLoan(Loan loan)
    {
        _loans.Add(loan);
    }

    public string GetInfo()
    {
        return $"{Name} (ID: {MemberId})\n" +
               $"Email: {Email}\n" +
               $"Medlem sedan: {MemberSince:yyyy-MM-dd}\n" +
               $"Antal aktiva lån: {_loans.Count(l => !l.IsReturned)}";
    }

    public bool Matches(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return false;

        searchTerm = searchTerm.ToLower();
        return Name.ToLower().Contains(searchTerm) ||
               MemberId.ToLower().Contains(searchTerm) ||
               Email.ToLower().Contains(searchTerm);
    }
}