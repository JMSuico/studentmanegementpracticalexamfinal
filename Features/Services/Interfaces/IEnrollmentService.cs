using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Data.Enums;

namespace StudentManagementSystem.Features.Services.Interfaces;

public interface IEnrollmentService
{
    Task<List<Enrollment>> GetAllAsync();
    Task<List<Enrollment>> GetByStudentIdAsync(int studentId);
    Task<List<Enrollment>> GetPendingAsync();
    Task<bool> RequestEnrollmentAsync(int studentId, int subjectId);
    Task<bool> ApproveEnrollmentAsync(int id);
    Task<bool> RejectEnrollmentAsync(int id);
}
