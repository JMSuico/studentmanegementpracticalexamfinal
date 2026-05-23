using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Repositories.Interfaces;
using StudentManagementSystem.Features.Services.Interfaces;

namespace StudentManagementSystem.Features.Services.Implementations;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _gradeRepository;

    public GradeService(IGradeRepository gradeRepository)
    {
        _gradeRepository = gradeRepository;
    }

    public async Task<List<Grade>> GetAllAsync() => await _gradeRepository.GetAllAsync();
    public async Task<Grade?> GetByIdAsync(int id) => await _gradeRepository.GetByIdAsync(id);
    public async Task<List<Grade>> GetByStudentIdAsync(int studentId) => await _gradeRepository.GetByStudentIdAsync(studentId);
    public async Task AddAsync(Grade grade) => await _gradeRepository.AddAsync(grade);
    public async Task UpdateAsync(Grade grade) => await _gradeRepository.UpdateAsync(grade);
    public async Task DeleteAsync(int id) => await _gradeRepository.DeleteAsync(id);
}
