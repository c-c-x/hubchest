using App.Business.Data;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.User.Server;

using UserEntity = App.Business.Models.User.Entity.User;

/// <summary>
/// 用户模块应用服务 — 用户资料管理
/// </summary>
public class UserServer
{
    private readonly AppDbContext _db;

    public UserServer(AppDbContext db)
    {
        _db = db;
    }

    public async Task<UserEntity?> GetByIdAsync(long id)
    {
        return await _db.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<string>> GetUserRolesAsync(long userId)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.Role.Name)
            .ToListAsync();
    }

    public async Task<(bool Success, string Error)> UpdateProfileAsync(
        long userId, string? nickname, string? avatarUrl, string? bio, byte? gender, DateTime? birthday)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return (false, "用户不存在");

        if (nickname != null) user.Nickname = nickname;
        if (avatarUrl != null) user.AvatarUrl = avatarUrl;
        if (bio != null) user.Bio = bio;
        if (gender.HasValue) user.Gender = gender;
        if (birthday.HasValue) user.Birthday = birthday;

        await _db.SaveChangesAsync();
        return (true, "");
    }
}
