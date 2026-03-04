using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Equipment;
using HumesMES.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumesMES.Api.Controllers;

[ApiController]
[Route("api/equip/org")]
[Authorize]
public class EquipOrgController(IEquipOrgService svc) : ControllerBase
{
    [HttpGet("tree")]
    public async Task<IActionResult> GetTree([FromQuery] long? orgId, CancellationToken ct)
        => Ok(await svc.GetTreeAsync(orgId, ct));

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] WorkshopLineQuery query, CancellationToken ct)
        => Ok(await svc.GetPagedAsync(query, ct));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
        => Ok(await svc.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] WorkshopLineCreateRequest request, CancellationToken ct)
        => Ok(await svc.CreateAsync(request, ct));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] WorkshopLineUpdateRequest request, CancellationToken ct)
        => Ok(await svc.UpdateAsync(id, request, ct));

    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
        => Ok(await svc.DeleteBatchAsync(ids, ct));
}

[ApiController]
[Route("api/equip/device")]
[Authorize]
public class EquipDeviceController(IEquipDeviceService svc, IWebHostEnvironment env) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] DeviceQuery query, CancellationToken ct)
        => Ok(await svc.GetPagedAsync(query, ct));

    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await svc.GetAllSimpleAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DeviceCreateRequest request, CancellationToken ct)
        => Ok(await svc.CreateAsync(request, ct));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] DeviceUpdateRequest request, CancellationToken ct)
        => Ok(await svc.UpdateAsync(id, request, ct));

    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
        => Ok(await svc.DeleteBatchAsync(ids, ct));

    [HttpPost("{id:long}/image")]
    [RequestSizeLimit(4 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(long id, IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0) return Ok(ApiResult<string>.Fail(400, "请选择文件"));
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".webp"))
            return Ok(ApiResult<string>.Fail(400, "仅支持 JPG/PNG/GIF/WebP"));

        var saveDir = Path.Combine(env.WebRootPath, "uploads", "devices");
        Directory.CreateDirectory(saveDir);
        var fileName = $"{id}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
        var savePath = Path.Combine(saveDir, fileName);
        await using var stream = new FileStream(savePath, FileMode.Create);
        await file.CopyToAsync(stream, ct);

        var url = $"/uploads/devices/{fileName}";
        await svc.UpdateImageAsync(id, url, ct);
        return Ok(ApiResult<string>.Ok(url));
    }

    [HttpGet("{deviceId:long}/tools")]
    public async Task<IActionResult> GetTools(long deviceId, CancellationToken ct)
        => Ok(await svc.GetToolsAsync(deviceId, ct));

    [HttpPost("{deviceId:long}/tools")]
    public async Task<IActionResult> SaveTool(long deviceId, [FromQuery] long? toolId, [FromBody] ToolPositionSaveRequest request, CancellationToken ct)
        => Ok(await svc.SaveToolAsync(deviceId, toolId, request, ct));

    [HttpDelete("tools/{toolId:long}")]
    public async Task<IActionResult> DeleteTool(long toolId, CancellationToken ct)
        => Ok(await svc.DeleteToolAsync(toolId, ct));
}
