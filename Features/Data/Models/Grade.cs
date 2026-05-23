using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Features.Data.Models;

/// <summary>
/// Represents a Grade entity linked to a Student and a Subject.
/// </summary>
public class Grade
{
    [Key]
    public int Id { get; set; }

    // Foreign Key to Student
    [Required]
    public int StudentId { get; set; }

    [ForeignKey("StudentId")]
    public Student Student { get; set; } = null!;

    // Foreign Key to Subject
    [Required]
    public int SubjectId { get; set; }

    [ForeignKey("SubjectId")]
    public Subject Subject { get; set; } = null!;

    [Required]
    public double Midterm { get; set; }

    [Required]
    public double Final { get; set; }

    [Required]
    [MaxLength(255)]
    public string Remarks { get; set; } = string.Empty;
}
