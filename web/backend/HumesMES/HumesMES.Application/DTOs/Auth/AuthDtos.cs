namespace HumesMES.Application.DTOs.Auth;

public record LoginRequest(string UserName, string Password, string? ClientType);

public record LoginResponse(long UserId, string UserName, string RealName, string Role, string Token);
