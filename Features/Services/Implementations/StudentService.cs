using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Repositories.Interfaces;
using StudentManagementSystem.Features.Services.Interfaces;

namespace StudentManagementSystem.Features.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<List<Student>> GetAllAsync() => await _studentRepository.GetAllAsync();
    public async Task<Student?> GetByIdAsync(int id) => await _studentRepository.GetByIdAsync(id);
    public async Task<Student?> GetByUserIdAsync(int userId) => await _studentRepository.GetByUserIdAsync(userId);
    public async Task AddAsync(Student student) => await _studentRepository.AddAsync(student);
    public async Task UpdateAsync(Student student) => await _studentRepository.UpdateAsync(student);
    public async Task DeleteAsync(int id) => await _studentRepository.DeleteAsync(id);
}
