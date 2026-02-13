using BibliotekSystem.App;

namespace BibliotekSystem.Tests;

public class LibraryStatisticsTests
{
    [Fact]
    public void GetTotalBooks_ShouldReturnCorrectCount()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Book 1", "Author 1", 2020));
        library.AddBook(new Book("456", "Book 2", "Author 2", 2021));
        library.AddBook(new Book("789", "Book 3", "Author 3", 2022));

        // Act
        var totalBooks = library.GetTotalBooks();

        // Assert
        Assert.Equal(3, totalBooks);
    }

    [Fact]
    public void GetBorrowedBooksCount_ShouldReturnCorrectCount()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Book 1", "Author 1", 2020));
        library.AddBook(new Book("456", "Book 2", "Author 2", 2021));
        library.AddMember(new Member("M001", "Test User", "test@test.com"));

        // Act
        library.BorrowBook("123", "M001");
        var borrowedCount = library.GetBorrowedBooksCount();

        // Assert
        Assert.Equal(1, borrowedCount);
    }

    [Fact]
    public void GetMostActiveBorrower_ShouldReturnMemberWithMostLoans()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Book 1", "Author 1", 2020));
        library.AddBook(new Book("456", "Book 2", "Author 2", 2021));
        library.AddBook(new Book("789", "Book 3", "Author 3", 2022));

        library.AddMember(new Member("M001", "Anna", "anna@test.com"));
        library.AddMember(new Member("M002", "Erik", "erik@test.com"));

        library.BorrowBook("123", "M001");
        library.BorrowBook("456", "M001");
        library.BorrowBook("789", "M002");

        // Act
        var mostActive = library.GetMostActiveBorrower();

        // Assert
        Assert.NotNull(mostActive);
        Assert.Equal("M001", mostActive.MemberId);
        Assert.Equal("Anna", mostActive.Name);
    }

    [Fact]
    public void SortBooksByTitle_ShouldReturnAlphabeticalOrder()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Zebra", "Author 1", 2020));
        library.AddBook(new Book("456", "Apple", "Author 2", 2021));
        library.AddBook(new Book("789", "Mango", "Author 3", 2022));

        // Act
        var sortedBooks = library.SortBooksByTitle();

        // Assert
        Assert.Equal(3, sortedBooks.Count);
        Assert.Equal("Apple", sortedBooks[0].Title);
        Assert.Equal("Mango", sortedBooks[1].Title);
        Assert.Equal("Zebra", sortedBooks[2].Title);
    }

    [Fact]
    public void SortBooksByYear_ShouldReturnChronologicalOrder()
    {
        // Arrange
        var library = new Library();
        library.AddBook(new Book("123", "Book 1", "Author 1", 2022));
        library.AddBook(new Book("456", "Book 2", "Author 2", 2020));
        library.AddBook(new Book("789", "Book 3", "Author 3", 2021));

        // Act
        var sortedBooks = library.SortBooksByYear();

        // Assert
        Assert.Equal(3, sortedBooks.Count);
        Assert.Equal(2020, sortedBooks[0].PublishedYear);
        Assert.Equal(2021, sortedBooks[1].PublishedYear);
        Assert.Equal(2022, sortedBooks[2].PublishedYear);
    }
}