using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Core.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    [Range(1000, 2100)]
    public int PublishedYear { get; set; }

    public bool IsAvailable { get; set; } = true;

    // Navigation properties för EF
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}