using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Humes.WebApi.Common;
using Humes.WebApi.Data;
using Humes.WebApi.Entities.System;

namespace Humes.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly SystemDbContext _db;

    public UserController(SystemDbContext db) => _db = db;

    /// <summary>分页列表</summary>
    [HttpGet("list")]
    public async Task<IActionResult> List(
        [FromQuery] string? userName,
        [FromQuery] string? realName,
        [FromQuery] string? role,
        [FromQuery] bool?   isEnabled,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = _db.SysUsers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(userName)) q = q.Where(x => x.UserName.Contains(userName));
        if (!string.IsNullOrWhiteSpace(realName))  q = q.Where(x => x.RealName != null && x.RealName.Contains(realName));
        if (!string.IsNullOrWhiteSpace(role))       q = q.Where(x => x.Role == role);
        if (isEnabled.HasValue)                     q = q.Where(x => x.IsEnabled == isEnabled.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreatedAt)
                           .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(ApiResult.Ok(new { total, items }));
    }

    /// <summary>新建用户</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
    {
        if (await _db.SysUsers.AnyAsync(x => x.UserName == dto.UserName))
            return BadRequest(ApiResult.Fail("用户名已存在"));

        var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var user = new SysUser
        {
            UserName     = dto.UserName,
            PasswordHash = hash,
            RealName     = dto.RealName,
            Role         = dto.Role ?? "operator",
            Phone        = dto.Phone,
            ClientType   = dto.ClientType ?? "web",
            CreatedBy    = "system",
            CreatedAt    = DateTime.UtcNow,
            UpdatedAt    = DateTime.UtcNow
        };
        _db.SysUsers.Add(user);
        await _db.SaveChangesAsync();
        return Ok(ApiResult.Ok(user.Id));
    }

    /// <summary>更新用户</summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UserUpdateDto dto)
    {
        var user = await _db.SysUsers.FindAsync(id);
        if (user == null) return NotFound(ApiResult.Fail("用户不存在"));

        user.RealName   = dto.RealName   ?? user.RealName;
        user.Role       = dto.Role       ?? user.Role;
        user.Phone      = dto.Phone      ?? user.Phone;
        user.ClientType = dto.ClientType ?? user.ClientType;
        user.UpdatedAt  = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(ApiResult.Ok(null));
    }

    /// <summary>批量删除（软删除）</summary>
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] BatchDeleteDto dto)
    {
        var users = await _db.SysUsers.Where(x => dto.Ids.Contains(x.Id)).ToListAsync();
        users.ForEach(u => { u.IsDeleted = true; u.UpdatedAt = DateTime.UtcNow; });
        await _db.SaveChangesAsync();
        return Ok(ApiResult.Ok(null));
    }

    /// <summary>重置密码</summary>
    [HttpPost("{id:long}/reset-password")]
    public async Task<IActionResult> ResetPassword(long id, [FromBody] ResetPasswordDto dto)
    {
        var user = await _db.SysUsers.FindAsync(id);
        if (user == null) return NotFound(ApiResult.Fail("用户不存在"));
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.UpdatedAt    = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(ApiResult.Ok(null));
    }
}

public record UserCreateDto(string UserName, string Password, string? RealName, string? Role, string? Phone, string? ClientType);
public record UserUpdateDto(string? RealName, string? Role, string? Phone, string? ClientType);
public record ResetPasswordDto(string NewPassword);
public record BatchDeleteDto(List<long> Ids);
