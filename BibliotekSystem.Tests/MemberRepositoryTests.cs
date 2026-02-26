using LibrarySystem.Core.Models;
using LibrarySystem.Data;
using LibrarySystem.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BibliotekSystem.Tests;

public class MemberRepositoryTests
{
    private LibraryContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LibraryContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldSaveMemberToDatabase()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new MemberRepository(context);
        var member = new Member
        {
            MemberId = "M001",
            Name = "Anna Andersson",
            Email = "anna@test.com"
        };

        // Act
        await repository.AddAsync(member);

        // Assert
        var savedMember = await context.Members.FirstOrDefaultAsync(m => m.MemberId == "M001");
        Assert.NotNull(savedMember);
        Assert.Equal("Anna Andersson", savedMember.Name);
    }

    [Fact]
    public async Task GetByMemberIdAsync_ShouldReturnCorrectMember()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new MemberRepository(context);

        await repository.AddAsync(new Member { MemberId = "M001", Name = "Member 1", Email = "m1@test.com" });
        await repository.AddAsync(new Member { MemberId = "M002", Name = "Member 2", Email = "m2@test.com" });

        // Act
        var member = await repository.GetByMemberIdAsync("M002");

        // Assert
        Assert.NotNull(member);
        Assert.Equal("Member 2", member.Name);
    }

    [Fact]
    public async Task SearchAsync_ShouldFindMembersByName()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new MemberRepository(context);

        await repository.AddAsync(new Member { MemberId = "M001", Name = "Anna Andersson", Email = "anna@test.com" });
        await repository.AddAsync(new Member { MemberId = "M002", Name = "Erik Eriksson", Email = "erik@test.com" });
        await repository.AddAsync(new Member { MemberId = "M003", Name = "Anna Larsson", Email = "anna.l@test.com" });

        // Act
        var results = await repository.SearchAsync("Anna");

        // Assert
        Assert.Equal(2, results.Count());
        Assert.All(results, member => Assert.Contains("Anna", member.Name));
    }
}