using LibrarySystem.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Member> Members { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Konfigurera relationer
        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Book)
            .WithMany(b => b.Loans)
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Member)
            .WithMany(m => m.Loans)
            .HasForeignKey(l => l.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index för snabbare sökningar
        modelBuilder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();

        modelBuilder.Entity<Member>()
            .HasIndex(m => m.MemberId)
            .IsUnique();

        // Seed data (startdata)
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Böcker
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, ISBN = "978-91-0-012345-6", Title = "Sagan om ringen", Author = "J.R.R. Tolkien", PublishedYear = 1954, IsAvailable = true },
            new Book { Id = 2, ISBN = "978-91-0-012346-7", Title = "Hobbiten", Author = "J.R.R. Tolkien", PublishedYear = 1937, IsAvailable = true },
            new Book { Id = 3, ISBN = "978-91-0-012347-8", Title = "Harry Potter och de vises sten", Author = "J.K. Rowling", PublishedYear = 1997, IsAvailable = true },
            new Book { Id = 4, ISBN = "978-91-0-012348-9", Title = "1984", Author = "George Orwell", PublishedYear = 1949, IsAvailable = true },
            new Book { Id = 5, ISBN = "978-91-0-012349-0", Title = "Djurfarmen", Author = "George Orwell", PublishedYear = 1945, IsAvailable = true }
        );

        // Medlemmar - använd fasta datum
        modelBuilder.Entity<Member>().HasData(
            new Member { Id = 1, MemberId = "M001", Name = "Anna Andersson", Email = "anna@example.com", MemberSince = new DateTime(2024, 1, 1) },
            new Member { Id = 2, MemberId = "M002", Name = "Erik Eriksson", Email = "erik@example.com", MemberSince = new DateTime(2024, 6, 1) },
            new Member { Id = 3, MemberId = "M003", Name = "Lisa Larsson", Email = "lisa@example.com", MemberSince = new DateTime(2024, 9, 1) }
        );
    }
}