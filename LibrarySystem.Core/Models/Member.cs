using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Core.Models;

public class Member
{
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string MemberId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    public DateTime MemberSince { get; set; } = DateTime.Now;

    // Navigation properties
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}