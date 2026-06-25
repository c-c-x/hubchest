using App.Business.Authorization;
using App.Business.Data;
using App.Business.Models.Auth.Entity;
using App.Business.Models.Auth.Server;
using App.Business.Models.User.Server;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Business.Services;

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

        if (await db.Roles.AnyAsync())
            return;

        // 创建权限
        var permissions = PermissionPolicies.All
            .Select(p => new Models.Auth.Entity.Permission
            {
                Name = p.Name,
                DisplayName = p.DisplayName,
                GroupName = p.GroupName,
            })
            .ToList();

        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();

        // 创建管理员角色
        var adminRole = new Role
        {
            Name = "admin",
            DisplayName = "管理员",
            IsSystem = true,
            Description = "系统管理员，拥有所有权限",
        };
        db.Roles.Add(adminRole);

        // 创建普通用户角色
        var userRole = new Role
        {
            Name = "user",
            DisplayName = "普通用户",
            IsSystem = true,
            Description = "普通注册用户",
        };
        db.Roles.Add(userRole);

        // 创建版主角色
        var moderatorRole = new Role
        {
            Name = "moderator",
            DisplayName = "版主",
            IsSystem = true,
            Description = "内容审核与管理",
        };
        db.Roles.Add(moderatorRole);

        await db.SaveChangesAsync();

        // 管理员分配所有权限
        foreach (var perm in permissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });
        }

        // 普通用户分配基本权限
        var userPermNames = new[] { PermissionPolicies.PostView, PermissionPolicies.PostCreate, PermissionPolicies.UserView, PermissionPolicies.DashboardView };
        var userPermissions = permissions.Where(p => userPermNames.Contains(p.Name)).ToList();
        foreach (var perm in userPermissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = userRole.Id, PermissionId = perm.Id });
        }

        // 版主分配内容管理权限
        var modPermNames = new[] {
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

        // 创建默认管理员用户（密码: admin123）
        var adminUser = new Models.User.Entity.User
        {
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
