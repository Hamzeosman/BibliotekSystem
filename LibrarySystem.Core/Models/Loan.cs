using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Core.Models;

public class Loan
{
    public int Id { get; set; }

    // Foreign keys
    public int BookId { get; set; }
    public int MemberId { get; set; }

    [Required]
    public DateTime LoanDate { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    // Navigation properties
    public Book Book { get; set; } = null!;
    public Member Member { get; set; } = null!;

    // Computed properties
    public bool IsOverdue => !IsReturned && DateTime.Now > DueDate;
    public bool IsReturned => ReturnDate.HasValue;
}