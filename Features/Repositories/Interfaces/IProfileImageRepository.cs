using StudentManagementSystem.Features.Data.Models;

namespace StudentManagementSystem.Features.Repositories.Interfaces;

public interface IProfileImageRepository
{
    Task<ProfileImage?> GetByUserIdAsync(int userId);
    Task AddAsync(ProfileImage profileImage);
    Task UpdateAsync(ProfileImage profileImage);
    Task DeleteAsync(int id);
}
