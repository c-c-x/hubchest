using App.Business.Models.Auth.Dto;
using App.Business.Models.Auth.Server;
using App.Business.Models.User.Server;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace App.Web.Server.Controller;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthServer authServer, UserServer userServer) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authServer.LoginAsync(request);
        if (result == null)
            return Unauthorized(new { message = "用户名或密码错误" });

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

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var (success, error) = await authServer.RegisterAsync(request);
        if (!success)
            return BadRequest(new { message = error });

        return Ok(new { message = "注册成功" });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "已退出登录" });
    }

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
            user.Email,
            Roles = roles,
            Permissions = permissions,
        });
    }
}
