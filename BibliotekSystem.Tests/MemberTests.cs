using BibliotekSystem.App;

namespace BibliotekSystem.Tests;

public class MemberTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange & Act
        var member = new Member("M001", "Anna Andersson", "anna@test.com");

        // Assert
        Assert.Equal("M001", member.MemberId);
        Assert.Equal("Anna Andersson", member.Name);
        Assert.Equal("anna@test.com", member.Email);
        Assert.NotEqual(default(DateTime), member.MemberSince);
    }

    [Theory]
    [InlineData("Anna", true)]
    [InlineData("andersson", true)]
    [InlineData("M001", true)]
    [InlineData("anna@test.com", true)]
    [InlineData("Erik", false)]
    public void Matches_ShouldFindByVariousFields(string searchTerm, bool expected)
    {
        // Arrange
        var member = new Member("M001", "Anna Andersson", "anna@test.com");

        // Act
        var result = member.Matches(searchTerm);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetInfo_ShouldReturnFormattedString()
    {
        // Arrange
        var member = new Member("M001", "Anna Andersson", "anna@test.com");

        // Act
        var info = member.GetInfo();

        // Assert
        Assert.Contains("Anna Andersson", info);
        Assert.Contains("M001", info);
        Assert.Contains("anna@test.com", info);
    }

    [Fact]
    public void AddLoan_ShouldIncreaseLoansCount()
    {
        // Arrange
        var member = new Member("M001", "Anna Andersson", "anna@test.com");
        var book = new Book("123", "Test Book", "Test Author", 2024);
        var loan = new Loan(book, member, DateTime.Now, DateTime.Now.AddDays(14));

        // Act
        member.AddLoan(loan);

        // Assert
        Assert.Equal(1, member.Loans.Count);
    }
}