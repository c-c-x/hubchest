using App.Business.Data;
using App.Business.Models.User.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Business.Authorization;

public class PermissionAuthorizationHandler(
    AppDbContext db,
    UserManager<User> userManager) : AuthorizationHandler<PermissionRequirement>
{
    private readonly AppDbContext _db = db;
    private readonly UserManager<User> _userManager = userManager;

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userIdStr = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userIdStr == null || !long.TryParse(userIdStr, out var userId))
            return;

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return;

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Count == 0) return;

        var hasPermission = await _db.RolePermissions
            .AnyAsync(rp => roles.Contains(rp.Role.Name!) && rp.Permission.Name == requirement.Permission);

        if (hasPermission)
            context.Succeed(requirement);
    }
}
