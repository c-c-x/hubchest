namespace App.Business.Models.Auth.Dto;

/// <summary>
/// 登录响应
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// 用户ID
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public required string UserName { get; set; }

    /// <summary>
    /// 显示昵称
    /// </summary>
    public required string Nickname { get; set; }

    /// <summary>
    /// 头像URL
    /// </summary>
    public required string AvatarUrl { get; set; }

    /// <summary>
    /// 身份认证 Token（JWT）
    /// </summary>
    public required string Token { get; set; }

    /// <summary>
    /// 角色列表
    /// </summary>
    public List<string> Roles { get; set; } = new();

    /// <summary>
    /// 权限列表
    /// </summary>
    public List<string> Permissions { get; set; } = new();
}
