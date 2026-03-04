using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Equipment;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.Equipment;
using HumesMES.Infrastructure.Persistence;
using HumesMES.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace HumesMES.Infrastructure.Services;

public class EquipDeviceService : IEquipDeviceService
{
    private readonly SystemDbContext    _db;
    private readonly CurrentUserService _cu;

    public EquipDeviceService(SystemDbContext db, CurrentUserService cu) { _db = db; _cu = cu; }

    public async Task<ApiResult<PagedResult<DeviceListItem>>> GetPagedAsync(DeviceQuery query, CancellationToken ct = default)
    {
        var q = _db.Devices.Where(x => !x.IsDeleted);
        if (query.OrgId.HasValue)                            q = q.Where(x => x.OrgId == query.OrgId.Value);
        if (!string.IsNullOrWhiteSpace(query.DeviceNo))      q = q.Where(x => x.DeviceNo.Contains(query.DeviceNo));
        if (!string.IsNullOrWhiteSpace(query.DeviceName))    q = q.Where(x => x.DeviceName.Contains(query.DeviceName));
        if (!string.IsNullOrWhiteSpace(query.DeviceType))    q = q.Where(x => x.DeviceType == query.DeviceType);

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(x => x.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);

        return ApiResult<PagedResult<DeviceListItem>>.Ok(new()
        {
            Items = items.Select(ToListItem).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<List<DeviceSimpleItem>>> GetAllSimpleAsync(CancellationToken ct = default)
    {
        var list = await _db.Devices.Where(x => !x.IsDeleted)
            .OrderBy(x => x.DeviceNo)
            .Select(x => new DeviceSimpleItem(x.Id, x.DeviceNo, x.DeviceName, x.DeviceType))
            .ToListAsync(ct);
        return ApiResult<List<DeviceSimpleItem>>.Ok(list);
    }

    public async Task<ApiResult<long>> CreateAsync(DeviceCreateRequest request, CancellationToken ct = default)
    {
        if (await _db.Devices.AnyAsync(x => !x.IsDeleted && x.DeviceNo == request.DeviceNo, ct))
            return ApiResult<long>.Fail(400, "设备编号已存在");

        var entity = new EqDevice
        {
            OrgId = request.OrgId, OrgName = request.OrgName,
            LineId = request.LineId, LineName = request.LineName,
            DeviceNo = request.DeviceNo, DeviceName = request.DeviceName,
            DeviceType = request.DeviceType, DeviceModel = request.DeviceModel,
            IsScheduling = request.IsScheduling ?? false,
            Channel = request.Channel, ChannelCount = request.ChannelCount ?? 0,
            DeviceIp = request.DeviceIp, Remark = request.Remark,
            DeviceStatus = "offline",
            CreatedBy = _cu.CurrentUserName,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        _db.Devices.Add(entity);
        await _db.SaveChangesAsync(ct);
        return ApiResult<long>.Ok(entity.Id);
    }

    public async Task<ApiResult> UpdateAsync(long id, DeviceUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Devices.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (entity is null) return ApiResult.Fail(404, "设备不存在");

        if (request.OrgId.HasValue)                   entity.OrgId        = request.OrgId;
        if (request.OrgName      is not null)          entity.OrgName       = request.OrgName;
        if (request.LineId       is not null)          entity.LineId        = request.LineId;
        if (request.LineName     is not null)          entity.LineName      = request.LineName;
        if (request.DeviceNo     is not null)          entity.DeviceNo      = request.DeviceNo;
        if (request.DeviceName   is not null)          entity.DeviceName    = request.DeviceName;
        if (request.DeviceType   is not null)          entity.DeviceType    = request.DeviceType;
        if (request.DeviceModel  is not null)          entity.DeviceModel   = request.DeviceModel;
        if (request.IsScheduling.HasValue)             entity.IsScheduling  = request.IsScheduling.Value;
        if (request.Channel      is not null)          entity.Channel       = request.Channel;
        if (request.ChannelCount.HasValue)             entity.ChannelCount  = request.ChannelCount.Value;
        if (request.DeviceIp     is not null)          entity.DeviceIp      = request.DeviceIp;
        if (request.Remark       is not null)          entity.Remark        = request.Remark;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> DeleteBatchAsync(List<long> ids, CancellationToken ct = default)
    {
        var entities = await _db.Devices.Where(x => ids.Contains(x.Id) && !x.IsDeleted).ToListAsync(ct);
        foreach (var e in entities) { e.IsDeleted = true; e.UpdatedAt = DateTime.UtcNow; }
        await _db.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> UpdateImageAsync(long id, string imgUrl, CancellationToken ct = default)
    {
        var entity = await _db.Devices.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (entity is null) return ApiResult.Fail(404, "设备不存在");
        entity.DeviceImg = imgUrl; entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult<List<ToolPositionItem>>> GetToolsAsync(long deviceId, CancellationToken ct = default)
    {
        var list = await _db.ToolPositions.Where(x => x.DeviceId == deviceId)
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .Select(x => new ToolPositionItem(x.Id, x.DeviceId, x.ToolName, x.ToolNo, x.Channel, x.SortOrder))
            .ToListAsync(ct);
        return ApiResult<List<ToolPositionItem>>.Ok(list);
    }

    public async Task<ApiResult<long>> SaveToolAsync(long deviceId, long? toolId, ToolPositionSaveRequest request, CancellationToken ct = default)
    {
        if (toolId.HasValue)
        {
            var entity = await _db.ToolPositions.FindAsync(new object[] { toolId.Value }, ct);
            if (entity is null) return ApiResult<long>.Fail(404, "刀位不存在");
            entity.ToolName = request.ToolName; entity.ToolNo = request.ToolNo;
            entity.Channel = request.Channel; entity.SortOrder = request.SortOrder;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return ApiResult<long>.Ok(entity.Id);
        }
        else
        {
            var entity = new EqToolPosition
            {
                DeviceId = deviceId, ToolName = request.ToolName, ToolNo = request.ToolNo,
                Channel = request.Channel, SortOrder = request.SortOrder,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
            };
            _db.ToolPositions.Add(entity);
            await _db.SaveChangesAsync(ct);
            return ApiResult<long>.Ok(entity.Id);
        }
    }

    public async Task<ApiResult> DeleteToolAsync(long toolId, CancellationToken ct = default)
    {
        var entity = await _db.ToolPositions.FindAsync(new object[] { toolId }, ct);
        if (entity is null) return ApiResult.Fail(404, "刀位不存在");
        _db.ToolPositions.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    private static DeviceListItem ToListItem(EqDevice x) => new(
        x.Id, x.OrgId, x.OrgName, x.LineId, x.LineName,
        x.DeviceNo, x.DeviceName, x.DeviceType, x.DeviceModel, x.DeviceImg,
        x.DeviceStatus, x.IsScheduling, x.Channel, x.ChannelCount, x.DeviceIp,
        x.Remark, x.CreatedBy, x.CreatedAt, x.UpdatedAt);
}
