using App.Business.Data;
using App.Business.Models.Auth.Dto;
using App.Business.Models.Auth.Entity;
using App.Business.Models.User.Entity;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwtService;

    public AuthService(AppDbContext db, JwtService jwtService)
    {
        _db = db;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.UserName == request.UserName);

        if (user == null || !PasswordHelper.Verify(request.Password, user.PasswordHash))
            return null;

        user.LastLoginTime = DateTime.Now;
        await _db.SaveChangesAsync();

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToList();

        var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(System.Security.Claims.ClaimTypes.Name, user.UserName),
        };
        claims.AddRange(roles.Select(r => new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, r)));

        var token = _jwtService.GenerateToken(claims);

        return new LoginResponse
        {
            UserId = user.Id,
            UserName = user.UserName,
            Nickname = user.Nickname,
            AvatarUrl = user.AvatarUrl,
            Token = token,
            Roles = roles,
            Permissions = permissions,
        };
    }

    public async Task<(bool Success, string Error)> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.UserName == request.UserName))
            return (false, "用户名已存在");

        if (await _db.Users.AnyAsync(u => u.Email == request.Email))
            return (false, "邮箱已被注册");

        if (await _db.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber))
            return (false, "手机号已被注册");

        var user = new User
        {
            UserName = request.UserName,
            PasswordHash = PasswordHelper.Hash(request.Password),
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Nickname = request.Nickname,
            AvatarUrl = "/default-avatar.png",
            Bio = "",
            LastLoginIp = "0.0.0.0",
            ExtData = "{}",
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // 为新用户自动分配默认角色
        var defaultRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "user");
        if (defaultRole != null)
        {
            _db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = defaultRole.Id });
            await _db.SaveChangesAsync();
        }

        return (true, "");
    }

    public async Task<User?> GetUserByIdAsync(long userId)
    {
        return await _db.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task<List<string>> GetUserPermissionsAsync(long userId)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<string>> GetUserRolesAsync(long userId)
    {
        return await _db.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.Role.Name)
            .ToListAsync();
    }
}
