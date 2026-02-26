using LibrarySystem.Core.Models;

namespace LibrarySystem.Core.Interfaces;

public interface ILoanRepository
{
    Task<IEnumerable<Loan>> GetAllAsync();
    Task<Loan?> GetByIdAsync(int id);
    Task<IEnumerable<Loan>> GetActiveLoansAsync();
    Task<IEnumerable<Loan>> GetOverdueLoansAsync();
    Task<Loan?> GetActiveLoanByBookIdAsync(int bookId);
    Task AddAsync(Loan loan);
    Task UpdateAsync(Loan loan);
    Task ReturnLoanAsync(int loanId);
}