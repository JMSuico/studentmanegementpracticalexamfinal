using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Features.Data.Models;

/// <summary>
/// Represents a profile image stored in the database, linked to a User.
/// </summary>
public class ProfileImage
{
    [Key]
    public int Id { get; set; }

    // Foreign Key to User
    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    [Required]
    public byte[] ImageData { get; set; } = Array.Empty<byte>();

    [Required]
    [MaxLength(50)]
    public string ContentType { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;
}
