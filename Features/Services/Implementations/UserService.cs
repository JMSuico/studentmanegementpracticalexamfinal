using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Repositories.Interfaces;
using StudentManagementSystem.Features.Services.Interfaces;

namespace StudentManagementSystem.Features.Services.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IStudentRepository _studentRepository;

    public UserService(IUserRepository userRepository, IStudentRepository studentRepository)
    {
        _userRepository = userRepository;
        _studentRepository = studentRepository;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User?> LoginAsync(string username, string password)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null) return null;
        // Simple password check (plain text for now)
        if (user.Password != password) return null;
        return user;
    }

    public async Task<bool> RegisterAsync(User user, Student? student)
    {
        // Check if username already exists
        var existing = await _userRepository.GetByUsernameAsync(user.Username);
        if (existing != null) return false;

        user.CreatedAt = DateTime.UtcNow;
        user.CreatedBy = "System";
        await _userRepository.AddAsync(user);

        // If registering as a Student, also create a Student record
        if (student != null)
        {
            student.UserId = user.Id;
            await _studentRepository.AddAsync(student);
        }

        return true;
    }

    public async Task UpdateAsync(User user)
    {
        await _userRepository.UpdateAsync(user);
    }

    public async Task DeleteAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }
}
