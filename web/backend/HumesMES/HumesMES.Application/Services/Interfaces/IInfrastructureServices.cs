namespace HumesMES.Application.Services.Interfaces;

/// <summary>密码哈希接口 —— Application 层声明，Infrastructure 层实现</summary>
public interface IPasswordHasher
{
    string  Hash(string password);
    bool    Verify(string password, string hash);
}

/// <summary>JWT Token 接口 —— Application 层声明，Infrastructure 层实现</summary>
public interface IJwtTokenService
{
    string GenerateToken(long userId, string userName, string role);
}
