namespace BibliotekSystem.App;

public class MemberRegistry
{
    private readonly List<Member> _members = new List<Member>();

    public void AddMember(Member member)
    {
        if (member == null)
            throw new ArgumentNullException(nameof(member));

        if (_members.Any(m => m.MemberId == member.MemberId))
            throw new Exception($"En medlem med ID {member.MemberId} finns redan registrerad.");

        _members.Add(member);
    }

    public List<Member> GetAllMembers()
    {
        return new List<Member>(_members);
    }

    public Member? FindById(string memberId)
    {
        return _members.FirstOrDefault(m => m.MemberId == memberId);
    }

    public List<Member> Search(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<Member>();

        return _members.Where(m => m.Matches(searchTerm)).ToList();
    }

    public int GetTotalCount()
    {
        return _members.Count;
    }
}