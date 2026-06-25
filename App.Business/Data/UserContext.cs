namespace App.Business.Data;

/// <summary>
/// 当前请求的用户上下文（Scoped），由中间件从 HttpContext 填充
/// </summary>
public class UserContext
{
    public long? UserId { get; set; }
}
