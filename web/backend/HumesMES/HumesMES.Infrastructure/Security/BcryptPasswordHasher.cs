using HumesMES.Application.Services.Interfaces;

namespace HumesMES.Infrastructure.Security;

/// <summary>BCrypt.Net-Next 密码哈希实现</summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password)   => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    public bool   Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
