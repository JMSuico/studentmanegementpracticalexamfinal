using StudentManagementSystem.Features.Data.Models;

namespace StudentManagementSystem.Features.Services.Interfaces;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> LoginAsync(string username, string password);
    Task<bool> RegisterAsync(User user, Student? student);
    Task UpdateAsync(User user);
    Task DeleteAsync(int id);
}
