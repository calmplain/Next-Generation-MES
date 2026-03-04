using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Auth;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Repositories;

namespace HumesMES.Application.Services;

/// <summary>认证服务 —— 仅负责业务逻辑，密码验证委托给 BCrypt（在 Infrastructure 注入的 IPasswordHasher）</summary>
public class AuthService(IUserRepository userRepo, IPasswordHasher hasher, IJwtTokenService jwt)
    : IAuthService
{
    public async Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await userRepo.GetByUserNameAsync(request.UserName, ct);
        if (user is null)
            return ApiResult<LoginResponse>.Fail(401, "用户名或密码错误");

        if (!user.IsEnabled)
            return ApiResult<LoginResponse>.Fail(403, "账户已被禁用");

        if (!hasher.Verify(request.Password, user.PasswordHash))
            return ApiResult<LoginResponse>.Fail(401, "用户名或密码错误");

        user.LastLoginAt = DateTime.UtcNow;
        await userRepo.UpdateAsync(user, ct);
        await userRepo.SaveChangesAsync(ct);

        var token = jwt.GenerateToken(user.Id, user.UserName, user.Role);
        return ApiResult<LoginResponse>.Ok(new LoginResponse(
            user.Id, user.UserName, user.RealName ?? user.UserName, user.Role, token));
    }
}
