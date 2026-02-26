using LibrarySystem.Core.Models;
using LibrarySystem.Data;
using LibrarySystem.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BibliotekSystem.Tests;

public class BookRepositoryTests
{
    private LibraryContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LibraryContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldSaveBookToDatabase()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);
        var book = new Book
        {
            ISBN = "123-456",
            Title = "Test Book",
            Author = "Test Author",
            PublishedYear = 2024
        };

        // Act
        await repository.AddAsync(book);

        // Assert
        var savedBook = await context.Books.FirstOrDefaultAsync(b => b.ISBN == "123-456");
        Assert.NotNull(savedBook);
        Assert.Equal("Test Book", savedBook.Title);
        Assert.Equal("Test Author", savedBook.Author);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllBooks()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        await repository.AddAsync(new Book { ISBN = "111", Title = "Book 1", Author = "Author 1", PublishedYear = 2020 });
        await repository.AddAsync(new Book { ISBN = "222", Title = "Book 2", Author = "Author 2", PublishedYear = 2021 });
        await repository.AddAsync(new Book { ISBN = "333", Title = "Book 3", Author = "Author 3", PublishedYear = 2022 });

        // Act
        var books = await repository.GetAllAsync();

        // Assert
        Assert.Equal(3, books.Count());
    }

    [Fact]
    public async Task GetByISBNAsync_ShouldReturnCorrectBook()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        await repository.AddAsync(new Book { ISBN = "111", Title = "Book 1", Author = "Author 1", PublishedYear = 2020 });
        await repository.AddAsync(new Book { ISBN = "222", Title = "Book 2", Author = "Author 2", PublishedYear = 2021 });

        // Act
        var book = await repository.GetByISBNAsync("222");

        // Assert
        Assert.NotNull(book);
        Assert.Equal("Book 2", book.Title);
        Assert.Equal("222", book.ISBN);
    }

    [Fact]
    public async Task SearchAsync_ShouldFindBooksByTitle()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        await repository.AddAsync(new Book { ISBN = "111", Title = "Harry Potter", Author = "J.K. Rowling", PublishedYear = 1997 });
        await repository.AddAsync(new Book { ISBN = "222", Title = "Lord of the Rings", Author = "Tolkien", PublishedYear = 1954 });
        await repository.AddAsync(new Book { ISBN = "333", Title = "The Hobbit", Author = "Tolkien", PublishedYear = 1937 });

        // Act
        var results = await repository.SearchAsync("Tolkien");

        // Assert
        Assert.Equal(2, results.Count());
        Assert.All(results, book => Assert.Contains("Tolkien", book.Author));
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyBook()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        var book = new Book { ISBN = "111", Title = "Original Title", Author = "Author", PublishedYear = 2020 };
        await repository.AddAsync(book);

        // Act
        book.Title = "Updated Title";
        await repository.UpdateAsync(book);

        // Assert
        var updatedBook = await repository.GetByISBNAsync("111");
        Assert.NotNull(updatedBook);
        Assert.Equal("Updated Title", updatedBook.Title);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveBook()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        var book = new Book { ISBN = "111", Title = "Book to Delete", Author = "Author", PublishedYear = 2020 };
        await repository.AddAsync(book);

        // Act
        await repository.DeleteAsync(book.Id);

        // Assert
        var deletedBook = await repository.GetByIdAsync(book.Id);
        Assert.Null(deletedBook);
    }

    [Fact]
    public async Task GetTotalCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        await repository.AddAsync(new Book { ISBN = "111", Title = "Book 1", Author = "Author 1", PublishedYear = 2020 });
        await repository.AddAsync(new Book { ISBN = "222", Title = "Book 2", Author = "Author 2", PublishedYear = 2021 });

        // Act
        var count = await repository.GetTotalCountAsync();

        // Assert
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task GetAvailableCountAsync_ShouldReturnOnlyAvailableBooks()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new BookRepository(context);

        await repository.AddAsync(new Book { ISBN = "111", Title = "Book 1", Author = "Author 1", PublishedYear = 2020, IsAvailable = true });
        await repository.AddAsync(new Book { ISBN = "222", Title = "Book 2", Author = "Author 2", PublishedYear = 2021, IsAvailable = false });
        await repository.AddAsync(new Book { ISBN = "333", Title = "Book 3", Author = "Author 3", PublishedYear = 2022, IsAvailable = true });

        // Act
        var count = await repository.GetAvailableCountAsync();

        // Assert
        Assert.Equal(2, count);
    }
}