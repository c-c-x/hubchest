using App.Business.Models.Auth.Dto;
using App.Business.Models.Auth.Server;
using App.Business.Models.User.Server;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace App.Web.AdminServer.Controller;

/// <summary>
/// 管理后台认证 — 管理员登录、登出、当前管理员信息
/// </summary>
[ApiController]
[Route("api/admin/auth")]
public class AdminAuthController(AuthServer authServer, UserServer userServer) : ControllerBase
{
    /// <summary>
    /// 管理员登录（仅允许 admin 角色）
    /// </summary>
    /// <param name="request">登录凭据（用户名 + 密码）</param>
    /// <returns>登录成功返回用户信息与 JWT Token，失败返回 401</returns>
    /// <response code="200">登录成功</response>
    /// <response code="401">用户名或密码错误，或非管理员账号</response>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authServer.LoginAsync(request);
        if (result == null)
            return Unauthorized(new { message = "用户名或密码错误" });

        if (!result.Roles.Contains("admin"))
            return Unauthorized(new { message = "无权访问管理后台" });

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.UserId.ToString()),
            new(ClaimTypes.Name, result.UserName),
        };
        claims.AddRange(result.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Ok(result);
    }

    /// <summary>
    /// 退出登录
    /// </summary>
    /// <response code="200">退出成功</response>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "已退出登录" });
    }

    /// <summary>
    /// 获取当前管理员信息（含角色和权限）
    /// </summary>
    /// <response code="200">返回管理员基本信息、角色列表和权限列表</response>
    /// <response code="401">未登录或会话已过期</response>
    [HttpPost("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdStr == null || !long.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var user = await userServer.GetByIdAsync(userId);
        if (user == null)
            return Unauthorized();

        var roles = await userServer.GetUserRolesAsync(userId);
        var permissions = await authServer.GetUserPermissionsAsync(userId);

        return Ok(new
        {
            user.Id,
            user.UserName,
            user.Nickname,
            user.AvatarUrl,
            Roles = roles,
            Permissions = permissions,
        });
    }
}
