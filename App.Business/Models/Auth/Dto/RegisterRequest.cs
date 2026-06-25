namespace App.Business.Models.Auth.Dto;

public class RegisterRequest
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Nickname { get; set; }
}
