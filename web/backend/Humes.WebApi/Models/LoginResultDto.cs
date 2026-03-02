namespace Humes.WebApi.Models;

public class LoginResultDto
{
    public long UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? RealName { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
