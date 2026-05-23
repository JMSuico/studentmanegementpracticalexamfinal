using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StudentManagementSystem.Features.Data.Enums;

namespace StudentManagementSystem.Features.Data.Models;

/// <summary>
/// Represents a student's enrollment request or approved enrollment for a subject.
/// </summary>
public class Enrollment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int StudentId { get; set; }

    [ForeignKey("StudentId")]
    public Student Student { get; set; } = null!;

    [Required]
    public int SubjectId { get; set; }

    [ForeignKey("SubjectId")]
    public Subject Subject { get; set; } = null!;

    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

    [Required]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
}
