using ChefaaApi.Data;
using ChefaaApi.DTOs;
using ChefaaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChefaaApi.Services;

public interface IProfileService
{
    Task<ProfileDto?> GetAsync(int userId);
    Task<ServiceResult<ProfileDto>> UpdateAsync(int userId, UpdateProfileDto dto);
    Task<ServiceResult<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
}

public class ProfileService : IProfileService
{
    private readonly AppDbContext _db;

    public ProfileService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProfileDto?> GetAsync(int userId)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
        return user == null ? null : ToDto(user);
    }

    public async Task<ServiceResult<ProfileDto>> UpdateAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ServiceResult<ProfileDto>.Fail("User not found.", 404);

        user.FullName = dto.FullName.Trim();
        user.PhoneNumber = dto.PhoneNumber.Trim();
        await _db.SaveChangesAsync();

        return ServiceResult<ProfileDto>.Ok(ToDto(user));
    }

    public async Task<ServiceResult<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null)
            return ServiceResult<bool>.Fail("User not found.", 404);

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            return ServiceResult<bool>.Fail("Current password is incorrect.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _db.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }

    private static ProfileDto ToDto(User u) => new()
    {
        UserId = u.UserId,
        FullName = u.FullName,
        Email = u.Email,
        PhoneNumber = u.PhoneNumber,
        Role = u.Role.ToString(),
        CreatedAt = u.CreatedAt
    };
}