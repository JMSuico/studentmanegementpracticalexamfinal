using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Data.Enums;
using StudentManagementSystem.Features.Repositories.Interfaces;
using StudentManagementSystem.Features.Services.Interfaces;

namespace StudentManagementSystem.Features.Services.Implementations;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollmentRepository;

    public EnrollmentService(IEnrollmentRepository enrollmentRepository)
    {
        _enrollmentRepository = enrollmentRepository;
    }

    public async Task<List<Enrollment>> GetAllAsync()
    {
        return await _enrollmentRepository.GetAllAsync();
    }

    public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
    {
        return await _enrollmentRepository.GetByStudentIdAsync(studentId);
    }

    public async Task<List<Enrollment>> GetPendingAsync()
    {
        return await _enrollmentRepository.GetPendingAsync();
    }

    public async Task<bool> RequestEnrollmentAsync(int studentId, int subjectId)
    {
        // Check if already enrolled or pending
        var existing = await _enrollmentRepository.GetByStudentAndSubjectAsync(studentId, subjectId);
        if (existing != null && (existing.Status == EnrollmentStatus.Pending || existing.Status == EnrollmentStatus.Approved))
        {
            return false; // Already requested or approved
        }

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            SubjectId = subjectId,
            EnrollmentDate = DateTime.UtcNow,
            Status = EnrollmentStatus.Pending
        };

        if (existing != null && existing.Status == EnrollmentStatus.Rejected)
        {
            // If previously rejected, update it to pending again instead of adding a new one
            existing.Status = EnrollmentStatus.Pending;
            existing.EnrollmentDate = DateTime.UtcNow;
            await _enrollmentRepository.UpdateAsync(existing);
        }
        else
        {
            await _enrollmentRepository.AddAsync(enrollment);
        }

        return true;
    }

    public async Task<bool> ApproveEnrollmentAsync(int id)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(id);
        if (enrollment == null || enrollment.Status != EnrollmentStatus.Pending) return false;

        enrollment.Status = EnrollmentStatus.Approved;
        await _enrollmentRepository.UpdateAsync(enrollment);
        return true;
    }

    public async Task<bool> RejectEnrollmentAsync(int id)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(id);
        if (enrollment == null || enrollment.Status != EnrollmentStatus.Pending) return false;

        enrollment.Status = EnrollmentStatus.Rejected;
        await _enrollmentRepository.UpdateAsync(enrollment);
        return true;
    }
}
