using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Repositories.Interfaces;
using StudentManagementSystem.Features.Services.Interfaces;

namespace StudentManagementSystem.Features.Services.Implementations;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjectRepository;

    public SubjectService(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<List<Subject>> GetAllAsync() => await _subjectRepository.GetAllAsync();
    public async Task<Subject?> GetByIdAsync(int id) => await _subjectRepository.GetByIdAsync(id);
    public async Task AddAsync(Subject subject) => await _subjectRepository.AddAsync(subject);
    public async Task UpdateAsync(Subject subject) => await _subjectRepository.UpdateAsync(subject);
    public async Task DeleteAsync(int id) => await _subjectRepository.DeleteAsync(id);
}
