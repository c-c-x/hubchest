using App.Business.Authorization;
using App.Business.Data;
using App.Business.Models.Auth.Entity;
using App.Business.Models.Auth.Server;
using App.Business.Models.User.Server;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Business.Services;

using Models.User.Entity;

public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessAuth(this IServiceCollection services)
    {
        services.AddScoped<AuthServer>();
        services.AddScoped<UserServer>();
        services.AddScoped<JwtService>();
        services.AddSingleton<SnowflakeId>();
        services.AddScoped<UserContext>();
        services.AddScoped<AuditInterceptor>();

        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }

    public static async Task SeedAuthDataAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var snowflake = scope.ServiceProvider.GetRequiredService<SnowflakeId>(); // 获取雪花ID生成器

        // 检查是否已有数据（仍可保留）
        if (await db.Roles.AnyAsync() || await db.Permissions.AnyAsync())
            return;

        //  创建权限时显式生成唯一 ID
        var permissions = PermissionPolicies.All
            .Select(p => new Permission
            {
                Id = snowflake.NextId(), // 关键：立即生成唯一ID
                Name = p.Name,
                DisplayName = p.DisplayName,
                GroupName = p.GroupName,
            })
            .ToList();

        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();

        //  创建角色时也显式生成 ID
        var adminRole = new Role
        {
            Id = snowflake.NextId(),
            Name = "admin",
            DisplayName = "管理员",
            IsSystem = true,
            Description = "系统管理员，拥有所有权限",
        };
        var userRole = new Role
        {
            Id = snowflake.NextId(),
            Name = "user",
            DisplayName = "普通用户",
            IsSystem = true,
            Description = "普通注册用户",
        };
        var moderatorRole = new Role
        {
            Id = snowflake.NextId(),
            Name = "moderator",
            DisplayName = "版主",
            IsSystem = true,
            Description = "内容审核与管理",
        };
        db.Roles.AddRange(adminRole, userRole, moderatorRole);
        await db.SaveChangesAsync();

        // 分配权限（管理员拥有所有权限）
        foreach (var perm in permissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });
        }

        // 普通用户权限...
        var userPermNames = new[]
        {
            PermissionPolicies.PostView, PermissionPolicies.PostCreate, PermissionPolicies.UserView,
            PermissionPolicies.DashboardView
        };
        var userPermissions = permissions.Where(p => userPermNames.Contains(p.Name)).ToList();
        foreach (var perm in userPermissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = userRole.Id, PermissionId = perm.Id });
        }

        // 版主权限...
        var modPermNames = new[]
        {
            PermissionPolicies.PostView, PermissionPolicies.PostCreate,
            PermissionPolicies.PostEdit, PermissionPolicies.PostDelete,
            PermissionPolicies.UserView, PermissionPolicies.DashboardView
        };
        var modPermissions = permissions.Where(p => modPermNames.Contains(p.Name)).ToList();
        foreach (var perm in modPermissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = moderatorRole.Id, PermissionId = perm.Id });
        }

        await db.SaveChangesAsync();

        //  创建管理员用户时也显式生成 ID
        var adminUser = new User
        {
            Id = snowflake.NextId(),
            UserName = "admin",
            PasswordHash = PasswordHelper.Hash("admin123"),
            Email = "admin@hubchest.com",
            PhoneNumber = "13800000000",
            Nickname = "管理员",
            AvatarUrl = "/default-avatar.png",
            Bio = "系统管理员",
            LastLoginIp = "0.0.0.0",
            ExtData = "{}",
        };
        db.Users.Add(adminUser);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
        await db.SaveChangesAsync();
    }
}

