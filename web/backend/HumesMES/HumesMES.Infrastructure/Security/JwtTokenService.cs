using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HumesMES.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HumesMES.Infrastructure.Security;

/// <summary>HS256 JWT Access Token 实现</summary>
public class JwtTokenService(IConfiguration config) : IJwtTokenService
{
    public string GenerateToken(long userId, string userName, string role)
    {
        var secret  = config["Jwt:Secret"]   ?? throw new InvalidOperationException("Jwt:Secret 未配置");
        var issuer  = config["Jwt:Issuer"]   ?? "HumesMES";
        var audience= config["Jwt:Audience"] ?? "HumesMES";
        int expDays = int.Parse(config["Jwt:ExpireDays"] ?? "7");

        var key  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,  userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, userName),
            new Claim(ClaimTypes.Role,              role),
            new Claim(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer:   issuer,
            audience: audience,
            claims:   claims,
            expires:  DateTime.UtcNow.AddDays(expDays),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
