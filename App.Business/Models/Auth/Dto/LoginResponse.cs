namespace App.Business.Models.Auth.Dto;

public class LoginResponse
{
    public long UserId { get; set; }
    public required string UserName { get; set; }
    public required string Nickname { get; set; }
    public required string AvatarUrl { get; set; }
    public required string Token { get; set; }
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}
