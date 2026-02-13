using BibliotekSystem.App;

namespace BibliotekSystem.Tests;

public class LibraryTests
{
    [Fact]
    public void BorrowBook_ShouldThrowException_WhenBookNotFound()
    {
        // Arrange
        var library = new Library();
        library.AddMember(new Member("M001", "Test User", "test@test.com"));

        // Act & Assert
        var exception = Assert.Throws<Exception>(() => library.BorrowBook("999", "M001"));
        Assert.Contains("hittades inte", exception.Message);
    }

    [Fact]
    public void BorrowBook_ShouldThrowException_WhenMemberNotFound()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Test Book", "Author", 2024));

        // Act & Assert
        var exception = Assert.Throws<Exception>(() => library.BorrowBook("123", "M999"));
        Assert.Contains("hittades inte", exception.Message);
    }

    [Fact]
    public void BorrowBook_ShouldThrowException_WhenBookAlreadyBorrowed()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Test Book", "Author", 2024));
        library.AddMember(new Member("M001", "User 1", "user1@test.com"));
        library.AddMember(new Member("M002", "User 2", "user2@test.com"));

        library.BorrowBook("123", "M001");

        // Act & Assert
        var exception = Assert.Throws<Exception>(() => library.BorrowBook("123", "M002"));
        Assert.Contains("redan utlånad", exception.Message);
    }

    [Fact]
    public void ReturnBook_ShouldMakeBookAvailable()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Test Book", "Author", 2024));
        library.AddMember(new Member("M001", "Test User", "test@test.com"));

        library.BorrowBook("123", "M001");

        // Act
        library.ReturnBook("123");
        var book = library.FindBookByISBN("123");

        // Assert
        Assert.NotNull(book);
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public void SearchBooks_ShouldReturnMatchingBooks()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Harry Potter", "J.K. Rowling", 1997));
        library.AddBook(new Book("456", "Lord of the Rings", "J.R.R. Tolkien", 1954));
        library.AddBook(new Book("789", "The Hobbit", "J.R.R. Tolkien", 1937));

        // Act
        var results = library.SearchBooks("Tolkien");

        // Assert
        Assert.Equal(2, results.Count);
        Assert.All(results, book => Assert.Contains("Tolkien", book.Author));
    }
}