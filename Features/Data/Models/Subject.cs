using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Features.Data.Models;

/// <summary>
/// Represents a Subject entity in the system.
/// </summary>
public class Subject
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string SubjectCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int Units { get; set; }

    // Navigation property for Grades
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();

    // Navigation property for Enrollments
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
