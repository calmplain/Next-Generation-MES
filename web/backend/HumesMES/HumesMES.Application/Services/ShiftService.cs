using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Shift;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.System;
using HumesMES.Domain.Repositories;

namespace HumesMES.Application.Services;

public class ShiftService(IShiftRepository repo) : IShiftService
{
    public async Task<ApiResult<PagedResult<ShiftListItem>>> GetPagedAsync(ShiftQuery query, CancellationToken ct = default)
    {
        var q = repo.Query().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(query.ShiftName)) q = q.Where(x => x.ShiftName.Contains(query.ShiftName));
        if (query.IsEnabled.HasValue)                    q = q.Where(x => x.IsEnabled == query.IsEnabled.Value);

        var (items, total) = await repo.GetPagedAsync(q.OrderBy(x => x.StartTime), query.Page, query.PageSize, ct);
        return ApiResult<PagedResult<ShiftListItem>>.Ok(new PagedResult<ShiftListItem>
        {
            Items = items.Select(ToListItem).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<long>> CreateAsync(ShiftCreateRequest request, CancellationToken ct = default)
    {
        if (await repo.IsShiftCodeExistsAsync(request.ShiftCode, null, ct))
            return ApiResult<long>.Fail(400, "班次编号已存在");

        var entity = new SysShift
        {
            ShiftCode   = request.ShiftCode,
            ShiftName   = request.ShiftName,
            StartTime   = TimeOnly.Parse(request.StartTime),
            EndTime     = TimeOnly.Parse(request.EndTime),
            CrossDay    = request.CrossDay ?? false,
            Color       = request.Color ?? "#3B5BFC",
            RestMinutes = request.RestMinutes ?? 0,
            WorkMinutes = request.WorkMinutes ?? 0,
            IsEnabled   = request.IsEnabled ?? true,
            Description = request.Description,
            Remark      = request.Remark,
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow
        };
        await repo.AddAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult<long>.Ok(entity.Id);
    }

    public async Task<ApiResult> UpdateAsync(long id, ShiftUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "班次不存在");

        if (request.ShiftName   is not null) entity.ShiftName   = request.ShiftName;
        if (request.StartTime   is not null) entity.StartTime   = TimeOnly.Parse(request.StartTime);
        if (request.EndTime     is not null) entity.EndTime     = TimeOnly.Parse(request.EndTime);
        if (request.CrossDay.HasValue)       entity.CrossDay    = request.CrossDay.Value;
        if (request.Color       is not null) entity.Color       = request.Color;
        if (request.RestMinutes.HasValue)    entity.RestMinutes = request.RestMinutes.Value;
        if (request.WorkMinutes.HasValue)    entity.WorkMinutes = request.WorkMinutes.Value;
        if (request.IsEnabled.HasValue)      entity.IsEnabled   = request.IsEnabled.Value;
        if (request.Description is not null) entity.Description = request.Description;
        if (request.Remark      is not null) entity.Remark      = request.Remark;
        entity.UpdatedAt = DateTime.UtcNow;

        await repo.UpdateAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> DeleteBatchAsync(List<long> ids, CancellationToken ct = default)
    {
        foreach (var id in ids)
        {
            var entity = await repo.GetByIdAsync(id, ct);
            if (entity is not null) await repo.SoftDeleteAsync(entity, ct);
        }
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    private static ShiftListItem ToListItem(SysShift x) => new(
        x.Id, x.ShiftCode, x.ShiftName,
        x.StartTime.ToString("HH:mm"), x.EndTime.ToString("HH:mm"),
        x.CrossDay, x.Color, x.RestMinutes, x.WorkMinutes,
        x.IsEnabled, x.Description, x.Remark,
        x.CreatedBy, x.CreatedAt, x.UpdatedAt);
}
