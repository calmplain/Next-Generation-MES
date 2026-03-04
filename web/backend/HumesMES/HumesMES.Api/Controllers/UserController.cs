using HumesMES.Application.Common;
using HumesMES.Application.DTOs.User;
using HumesMES.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/user")]
[Authorize]
public class UserController(IUserService userService, IWebHostEnvironment env) : ControllerBase
{
    /// <summary>分页查询</summary>
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] UserQuery query, CancellationToken ct)
        => Ok(await userService.GetPagedAsync(query, ct));

    /// <summary>新建用户</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateRequest request, CancellationToken ct)
        => Ok(await userService.CreateAsync(request, ct));

    /// <summary>修改用户</summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UserUpdateRequest request, CancellationToken ct)
        => Ok(await userService.UpdateAsync(id, request, ct));

    /// <summary>批量删除</summary>
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] BatchIdsRequest request, CancellationToken ct)
        => Ok(await userService.DeleteBatchAsync(request, ct));

    /// <summary>批量岗位认证</summary>
    [HttpPost("certify")]
    public async Task<IActionResult> BatchCertify([FromBody] BatchIdsRequest request, CancellationToken ct)
        => Ok(await userService.BatchCertifyAsync(request, ct));

    /// <summary>重置密码</summary>
    [HttpPut("{id:long}/password")]
    public async Task<IActionResult> ResetPassword(long id, [FromBody] ResetPasswordRequest request, CancellationToken ct)
        => Ok(await userService.ResetPasswordAsync(id, request, ct));

    /// <summary>上传头像（multipart/form-data，字段名 file）</summary>
    [HttpPost("{id:long}/avatar")]
    [RequestSizeLimit(4 * 1024 * 1024)]
    public async Task<IActionResult> UploadAvatar(long id, IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return Ok(ApiResult<string>.Fail(400, "请选择文件"));

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".webp"))
            return Ok(ApiResult<string>.Fail(400, "仅支持 JPG/PNG/GIF/WebP"));

        // 保存到 wwwroot/uploads/avatars/
        var saveDir = Path.Combine(env.WebRootPath, "uploads", "avatars");
        Directory.CreateDirectory(saveDir);
        var fileName = $"{id}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
        var savePath = Path.Combine(saveDir, fileName);

        await using (var stream = new FileStream(savePath, FileMode.Create))
            await file.CopyToAsync(stream, ct);

        // 返回可访问的相对 URL
        var url = $"/uploads/avatars/{fileName}";

        // 同步更新用户 avatar 字段
        await userService.UpdateAvatarAsync(id, url, ct);

        return Ok(ApiResult<string>.Ok(url));
    }
}
