using LibrarySystem.Core.Models;
using LibrarySystem.Data;
using LibrarySystem.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BibliotekSystem.Tests;

public class LoanRepositoryTests
{
    private LibraryContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LibraryContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldSaveLoanToDatabase()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new LoanRepository(context);

        var book = new Book { ISBN = "111", Title = "Test Book", Author = "Author", PublishedYear = 2024 };
        var member = new Member { MemberId = "M001", Name = "Test Member", Email = "test@test.com" };

        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14)
        };

        // Act
        await repository.AddAsync(loan);

        // Assert
        var savedLoan = await context.Loans.FirstOrDefaultAsync();
        Assert.NotNull(savedLoan);
        Assert.Equal(book.Id, savedLoan.BookId);
        Assert.Equal(member.Id, savedLoan.MemberId);
    }

    [Fact]
    public async Task GetActiveLoansAsync_ShouldReturnOnlyActiveLoans()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new LoanRepository(context);

        var book1 = new Book { ISBN = "111", Title = "Book 1", Author = "Author", PublishedYear = 2024 };
        var book2 = new Book { ISBN = "222", Title = "Book 2", Author = "Author", PublishedYear = 2024 };
        var member = new Member { MemberId = "M001", Name = "Member", Email = "test@test.com" };

        context.Books.AddRange(book1, book2);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var activeLoan = new Loan
        {
            BookId = book1.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            ReturnDate = null
        };

        var returnedLoan = new Loan
        {
            BookId = book2.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Now.AddDays(-20),
            DueDate = DateTime.Now.AddDays(-6),
            ReturnDate = DateTime.Now.AddDays(-5)
        };

        await repository.AddAsync(activeLoan);
        await repository.AddAsync(returnedLoan);

        // Act
        var activeLoans = await repository.GetActiveLoansAsync();

        // Assert
        Assert.Single(activeLoans);
        Assert.Null(activeLoans.First().ReturnDate);
    }

    [Fact]
    public async Task GetOverdueLoansAsync_ShouldReturnOverdueLoans()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new LoanRepository(context);

        var book = new Book { ISBN = "111", Title = "Book", Author = "Author", PublishedYear = 2024 };
        var member = new Member { MemberId = "M001", Name = "Member", Email = "test@test.com" };

        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var overdueLoan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Now.AddDays(-30),
            DueDate = DateTime.Now.AddDays(-5),
            ReturnDate = null
        };

        await repository.AddAsync(overdueLoan);

        // Act
        var overdueLoans = await repository.GetOverdueLoansAsync();

        // Assert
        Assert.Single(overdueLoans);
        Assert.True(overdueLoans.First().IsOverdue);
    }

    [Fact]
    public async Task ReturnLoanAsync_ShouldSetReturnDateAndMakeBookAvailable()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new LoanRepository(context);

        var book = new Book { ISBN = "111", Title = "Book", Author = "Author", PublishedYear = 2024, IsAvailable = false };
        var member = new Member { MemberId = "M001", Name = "Member", Email = "test@test.com" };

        context.Books.Add(book);
        context.Members.Add(member);
        await context.SaveChangesAsync();

        var loan = new Loan
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = DateTime.Now.AddDays(-10),
            DueDate = DateTime.Now.AddDays(4),
            ReturnDate = null
        };

        await repository.AddAsync(loan);

        // Act
        await repository.ReturnLoanAsync(loan.Id);

        // Assert
        var returnedLoan = await repository.GetByIdAsync(loan.Id);
        Assert.NotNull(returnedLoan);
        Assert.NotNull(returnedLoan.ReturnDate);
        Assert.True(returnedLoan.IsReturned);
        Assert.True(returnedLoan.Book.IsAvailable);
    }
}