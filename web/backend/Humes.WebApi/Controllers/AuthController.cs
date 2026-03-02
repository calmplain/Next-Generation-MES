using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Humes.WebApi.Common;
using Humes.WebApi.Data;
using Humes.WebApi.Models;

namespace Humes.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly MesDbContext _db;

    public AuthController(MesDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 登录（后续接入密码校验与 JWT）
    /// </summary>
    [HttpPost("login")]
    public async Task<ApiResult<LoginResultDto>> Login([FromBody] LoginRequestDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.UserName))
            return ApiResult<LoginResultDto>.Fail(400, "用户名不能为空");

        var user = await _db.SysUsers
            .FirstOrDefaultAsync(u => u.UserName == dto.UserName, ct);

        if (user == null)
            return ApiResult<LoginResultDto>.Fail(401, "用户不存在");

        // TODO: 使用 BCrypt 等校验 dto.Password 与 user.PasswordHash
        // if (!BCrypt.Verify(dto.Password, user.PasswordHash)) return Fail(401, "密码错误");

        user.LastLoginAt = DateTime.UtcNow;
        user.ClientType = dto.ClientType ?? "web";
        await _db.SaveChangesAsync(ct);

        return ApiResult<LoginResultDto>.Ok(new LoginResultDto
        {
            UserId = user.Id,
            UserName = user.UserName,
            RealName = user.RealName,
            Role = user.Role,
            Token = "TODO_JWT_" + user.Id
        });
    }
}
