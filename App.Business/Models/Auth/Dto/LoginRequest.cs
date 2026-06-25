namespace App.Business.Models.Auth.Dto;

/// <summary>
/// 登录请求参数
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// 用户名
    /// </summary>
    public required string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public required string Password { get; set; }
}
