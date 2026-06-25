namespace App.Business.Models.Auth.Dto;

/// <summary>
/// 注册请求参数
/// </summary>
public class RegisterRequest
{
    /// <summary>
    /// 用户名（唯一，登录用）
    /// </summary>
    public required string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public required string Password { get; set; }

    /// <summary>
    /// 电子邮箱（唯一）
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// 手机号码（唯一）
    /// </summary>
    public required string PhoneNumber { get; set; }

    /// <summary>
    /// 显示昵称
    /// </summary>
    public required string Nickname { get; set; }
}
