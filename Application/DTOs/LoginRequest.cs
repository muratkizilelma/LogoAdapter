namespace LogoAdapter.Api.Application.DTOs;

public class LoginRequest
{
    public required string FirmNo { get; set; }
    public required string Period { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
}
