using LibrarySystem.Core.Models;

namespace LibrarySystem.Core.Interfaces;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member?> GetByMemberIdAsync(string memberId);
    Task AddAsync(Member member);
    Task UpdateAsync(Member member);
    Task DeleteAsync(int id);
    Task<IEnumerable<Member>> SearchAsync(string searchTerm);
}