using BibliotekSystem.App;

namespace BibliotekSystem.Tests;

public class BookTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange & Act
        var book = new Book("978-91-0-012345-6", "Testbok", "Testförfattare", 2024);

        // Assert
        Assert.Equal("978-91-0-012345-6", book.ISBN);
        Assert.Equal("Testbok", book.Title);
        Assert.Equal("Testförfattare", book.Author);
        Assert.Equal(2024, book.PublishedYear);
    }

    [Fact]
    public void IsAvailable_ShouldBeTrueForNewBook()
    {
        // Arrange & Act
        var book = new Book("123", "Test", "Author", 2024);

        // Assert
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public void GetInfo_ShouldReturnFormattedString()
    {
        // Arrange
        var book = new Book("123", "Testbok", "Test Author", 2024);

        // Act
        var info = book.GetInfo();

        // Assert
        Assert.Contains("Testbok", info);
        Assert.Contains("Test Author", info);
        Assert.Contains("2024", info);
    }
}