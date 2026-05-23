using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Features.Data.Models;

/// <summary>
/// Represents a Student entity in the system.
/// Linked to a User account via UserId.
/// </summary>
public class Student
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string MiddleName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Year { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Section { get; set; } = string.Empty;

    // Foreign Key to the User account
    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    // Navigation property for Grades
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();

    // Navigation property for Enrollments
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
