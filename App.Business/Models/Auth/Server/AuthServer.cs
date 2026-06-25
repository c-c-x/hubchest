using System.Security.Claims;
using App.Business.Data;
using App.Business.Models.Auth.Dto;
using App.Business.Models.Auth.Entity;
using App.Business.Models.User.Entity;
using App.Business.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Models.Auth.Server;

using UserEntity = App.Business.Models.User.Entity.User;

/// <summary>
/// 认证模块应用服务 — 登录/注册/权限
/// </summary>
public class AuthServer
{
    private readonly UserManager<UserEntity> _userManager;
    private readonly SignInManager<UserEntity> _signInManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly JwtService _jwtService;
    private readonly AppDbContext _db;

    public AuthServer(
        UserManager<UserEntity> userManager,
        SignInManager<UserEntity> signInManager,
        RoleManager<Role> roleManager,
        JwtService jwtService,
        AppDbContext db)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
        _db = db;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByNameAsync(request.UserName);
        if (user == null) return null;

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded) return null;

        user.LastLoginTime = DateTime.Now;
        user.LastLoginIp = "0.0.0.0";
        await _userManager.UpdateAsync(user);

        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var permissions = await GetUserPermissionsAsync(user.Id);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = _jwtService.GenerateToken(claims);

        return new LoginResponse
        {
            UserId = user.Id,
            UserName = user.UserName!,
            Nickname = user.Nickname,
            AvatarUrl = user.AvatarUrl,
            Token = token,
            Roles = roles,
            Permissions = permissions,
        };
    }

    public async Task<(bool Success, string Error)> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByNameAsync(request.UserName);
        if (existingUser != null) return (false, "用户名已存在");

        var emailUser = await _userManager.FindByEmailAsync(request.Email);
        if (emailUser != null) return (false, "邮箱已被注册");

        var user = new UserEntity
        {
            UserName = request.UserName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Nickname = request.Nickname,
            AvatarUrl = "/default-avatar.png",
            Bio = "",
            LastLoginIp = "0.0.0.0",
            ExtData = "{}",
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

        // 分配默认角色
        if (!await _roleManager.RoleExistsAsync("user"))
        {
            await _roleManager.CreateAsync(new Role
            {
                Name = "user",
                DisplayName = "普通用户",
                IsSystem = true,
            });
        }
        await _userManager.AddToRoleAsync(user, "user");

        return (true, "");
    }

    public async Task<List<string>> GetUserPermissionsAsync(long userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return new();

        var roleNames = await _userManager.GetRolesAsync(user);

        return await _db.RolePermissions
            .Where(rp => roleNames.Contains(rp.Role.Name!))
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToListAsync();
    }
}
