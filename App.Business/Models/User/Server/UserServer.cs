using App.Business.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.User.Server;

using UserEntity = App.Business.Models.User.Entity.User;

/// <summary>
/// 用户模块应用服务 — 用户资料管理
/// </summary>
public class UserServer
{
    private readonly UserManager<UserEntity> _userManager;
    private readonly AppDbContext _db;

    public UserServer(UserManager<UserEntity> userManager, AppDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    public async Task<UserEntity?> GetByIdAsync(long id)
    {
        return await _userManager.FindByIdAsync(id.ToString());
    }

    public async Task<UserEntity?> GetByUserNameAsync(string userName)
    {
        return await _userManager.FindByNameAsync(userName);
    }

    public async Task<(bool Success, string Error)> UpdateProfileAsync(long userId, string? nickname, string? avatarUrl, string? bio, byte? gender, DateTime? birthday)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return (false, "用户不存在");

        if (nickname != null) user.Nickname = nickname;
        if (avatarUrl != null) user.AvatarUrl = avatarUrl;
        if (bio != null) user.Bio = bio;
        if (gender.HasValue) user.Gender = gender;
        if (birthday.HasValue) user.Birthday = birthday;

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded ? (true, "") : (false, string.Join(", ", result.Errors.Select(e => e.Description)));
    }

    public async Task<List<string>> GetRolesAsync(long userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return new();
        return (await _userManager.GetRolesAsync(user)).ToList();
    }
}
