using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Features.Data;
using StudentManagementSystem.Features.Data.Models;
using StudentManagementSystem.Features.Repositories.Interfaces;

namespace StudentManagementSystem.Features.Repositories.Implementations;

public class ProfileImageRepository : IProfileImageRepository
{
    private readonly AppDbContext _context;

    public ProfileImageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileImage?> GetByUserIdAsync(int userId)
    {
        return await _context.ProfileImages.FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task AddAsync(ProfileImage profileImage)
    {
        await _context.ProfileImages.AddAsync(profileImage);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ProfileImage profileImage)
    {
        _context.ProfileImages.Update(profileImage);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var image = await _context.ProfileImages.FindAsync(id);
        if (image != null)
        {
            _context.ProfileImages.Remove(image);
            await _context.SaveChangesAsync();
        }
    }
}
