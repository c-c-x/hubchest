using App.Business.Authorization;
using App.Business.Data;
using App.Business.Models.Auth.Entity;
using App.Business.Models.Auth.Server;
using App.Business.Models.User.Entity;
using App.Business.Models.User.Server;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace App.Business.Services;

public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessAuth(this IServiceCollection services)
    {
        services.AddScoped<AuthServer>();
        services.AddScoped<UserServer>();
        services.AddScoped<JwtService>();

        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }

    public static async Task SeedAuthDataAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await roleManager.RoleExistsAsync("admin"))
            return;

        // 创建权限
        var permissions = PermissionPolicies.All
            .Select(p => new Permission
            {
                Name = p.Name,
                DisplayName = p.DisplayName,
                GroupName = p.GroupName,
            })
            .ToList();

        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();

        // 创建角色
        var adminRole = new Role
        {
            Name = "admin",
            DisplayName = "管理员",
            IsSystem = true,
            Description = "系统管理员，拥有所有权限",
        };
        await roleManager.CreateAsync(adminRole);

        var userRole = new Role
        {
            Name = "user",
            DisplayName = "普通用户",
            IsSystem = true,
            Description = "普通注册用户",
        };
        await roleManager.CreateAsync(userRole);

        var moderatorRole = new Role
        {
            Name = "moderator",
            DisplayName = "版主",
            IsSystem = true,
            Description = "内容审核与管理",
        };
        await roleManager.CreateAsync(moderatorRole);

        // 管理员分配所有权限
        foreach (var perm in permissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });
        }

        // 普通用户分配基本权限
        var userPermNames = new[]
        {
            PermissionPolicies.PostView, PermissionPolicies.PostCreate,
            PermissionPolicies.UserView, PermissionPolicies.DashboardView
        };
        foreach (var perm in permissions.Where(p => userPermNames.Contains(p.Name)))
        {
            db.RolePermissions.Add(new RolePermission { RoleId = userRole.Id, PermissionId = perm.Id });
        }

        // 版主分配内容管理权限
        var modPermNames = new[]
        {
            PermissionPolicies.PostView, PermissionPolicies.PostCreate,
            PermissionPolicies.PostEdit, PermissionPolicies.PostDelete,
            PermissionPolicies.UserView, PermissionPolicies.DashboardView
        };
        foreach (var perm in permissions.Where(p => modPermNames.Contains(p.Name)))
        {
            db.RolePermissions.Add(new RolePermission { RoleId = moderatorRole.Id, PermissionId = perm.Id });
        }

        await db.SaveChangesAsync();

        // 创建默认管理员用户
        var adminUser = new User
        {
            UserName = "admin",
            Email = "admin@hubchest.com",
            PhoneNumber = "13800000000",
            Nickname = "管理员",
            AvatarUrl = "/default-avatar.png",
            Bio = "系统管理员",
            LastLoginIp = "0.0.0.0",
            ExtData = "{}",
        };
        var result = await userManager.CreateAsync(adminUser, "admin123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "admin");
        }
    }
}
