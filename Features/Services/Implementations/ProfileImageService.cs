using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Repositories.Interfaces;
using StudentManagementSystem.Features.Services.Interfaces;

namespace StudentManagementSystem.Features.Services.Implementations;

public class ProfileImageService : IProfileImageService
{
    private readonly IProfileImageRepository _profileImageRepository;

    public ProfileImageService(IProfileImageRepository profileImageRepository)
    {
        _profileImageRepository = profileImageRepository;
    }

    public async Task<ProfileImage?> GetByUserIdAsync(int userId)
    {
        return await _profileImageRepository.GetByUserIdAsync(userId);
    }

    public async Task SaveAsync(int userId, byte[] imageData, string contentType, string fileName)
    {
        var existing = await _profileImageRepository.GetByUserIdAsync(userId);
        if (existing != null)
        {
            existing.ImageData = imageData;
            existing.ContentType = contentType;
            existing.FileName = fileName;
            await _profileImageRepository.UpdateAsync(existing);
        }
        else
        {
            var profileImage = new ProfileImage
            {
                UserId = userId,
                ImageData = imageData,
                ContentType = contentType,
                FileName = fileName
            };
            await _profileImageRepository.AddAsync(profileImage);
        }
    }

    public async Task DeleteAsync(int id)
    {
        await _profileImageRepository.DeleteAsync(id);
    }
}
