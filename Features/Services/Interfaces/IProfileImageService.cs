using StudentManagementSystem.Features.Data.Models;

namespace StudentManagementSystem.Features.Services.Interfaces;

public interface IProfileImageService
{
    Task<ProfileImage?> GetByUserIdAsync(int userId);
    Task SaveAsync(int userId, byte[] imageData, string contentType, string fileName);
    Task DeleteAsync(int id);
}
