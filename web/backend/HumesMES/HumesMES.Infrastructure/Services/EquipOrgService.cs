using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Equipment;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.Equipment;
using HumesMES.Infrastructure.Persistence;
using HumesMES.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace HumesMES.Infrastructure.Services;

public class EquipOrgService : IEquipOrgService
{
    private readonly SystemDbContext    _db;
    private readonly CurrentUserService _cu;

    public EquipOrgService(SystemDbContext db, CurrentUserService cu) { _db = db; _cu = cu; }
    public async Task<ApiResult<List<WorkshopTreeNode>>> GetTreeAsync(long? orgId, CancellationToken ct = default)
    {
        var q = _db.WorkshopLines.Where(x => !x.IsDeleted);
        if (orgId.HasValue) q = q.Where(x => x.OrgId == orgId.Value);
        var all = await q.OrderBy(x => x.SortOrder).ThenBy(x => x.WorkshopId).ToListAsync(ct);

        var boundMap = new Dictionary<long, List<long>>();
        var wIds = all.Select(x => x.Id).ToList();
        if (wIds.Any())
        {
            var bindings = await _db.WorkshopDevices
                .Where(x => wIds.Contains(x.WorkshopLineId))
                .ToListAsync(ct);
            foreach (var b in bindings)
            {
                if (!boundMap.ContainsKey(b.WorkshopLineId)) boundMap[b.WorkshopLineId] = new();
                boundMap[b.WorkshopLineId].Add(b.DeviceId);
            }
        }

        var tree = all
            .GroupBy(x => new { x.WorkshopId, x.WorkshopName })
            .Select(g => new WorkshopTreeNode(
                g.Key.WorkshopId, g.Key.WorkshopName,
                g.Select(x => new WorkshopLineNode(
                    x.Id, x.LineId, x.LineName,
                    boundMap.TryGetValue(x.Id, out var ids) ? ids : new()))
                 .ToList()))
            .ToList();

        return ApiResult<List<WorkshopTreeNode>>.Ok(tree);
    }

    public async Task<ApiResult<PagedResult<WorkshopLineListItem>>> GetPagedAsync(WorkshopLineQuery query, CancellationToken ct = default)
    {
        var q = _db.WorkshopLines.Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(query.WorkshopName)) q = q.Where(x => x.WorkshopName.Contains(query.WorkshopName));
        if (!string.IsNullOrWhiteSpace(query.LineName))     q = q.Where(x => x.LineName!.Contains(query.LineName));
        if (query.OrgId.HasValue)                           q = q.Where(x => x.OrgId == query.OrgId.Value);

        var total = await q.CountAsync(ct);
        var items = await q.OrderBy(x => x.SortOrder).ThenByDescending(x => x.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);

        var wIds = items.Select(x => x.Id).ToList();
        var boundMap = new Dictionary<long, List<long>>();
        if (wIds.Any())
        {
            var bindings = await _db.WorkshopDevices.Where(x => wIds.Contains(x.WorkshopLineId)).ToListAsync(ct);
            foreach (var b in bindings)
            {
                if (!boundMap.ContainsKey(b.WorkshopLineId)) boundMap[b.WorkshopLineId] = new();
                boundMap[b.WorkshopLineId].Add(b.DeviceId);
            }
        }

        return ApiResult<PagedResult<WorkshopLineListItem>>.Ok(new()
        {
            Items = items.Select(x => ToListItem(x, boundMap)).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<WorkshopLineListItem>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.WorkshopLines.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (entity is null) return ApiResult<WorkshopLineListItem>.Fail(404, "记录不存在");

        var devIds = await _db.WorkshopDevices.Where(x => x.WorkshopLineId == id)
            .Select(x => x.DeviceId).ToListAsync(ct);
        return ApiResult<WorkshopLineListItem>.Ok(ToListItem(entity, new() { { id, devIds } }));
    }

    public async Task<ApiResult<long>> CreateAsync(WorkshopLineCreateRequest request, CancellationToken ct = default)
    {
        var entity = new EqWorkshopLine
        {
            OrgId = request.OrgId, OrgName = request.OrgName,
            WorkshopId = request.WorkshopId, WorkshopName = request.WorkshopName,
            LineId = request.LineId, LineName = request.LineName,
            Remark = request.Remark, SortOrder = request.SortOrder,
            CreatedBy = _cu.CurrentUserName,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        _db.WorkshopLines.Add(entity);
        await _db.SaveChangesAsync(ct);

        if (request.DeviceIds?.Any() == true)
        {
            var bindings = request.DeviceIds.Select(did => new EqWorkshopDevice
            { WorkshopLineId = entity.Id, DeviceId = did, CreatedAt = DateTime.UtcNow });
            _db.WorkshopDevices.AddRange(bindings);
            await _db.SaveChangesAsync(ct);
        }
        return ApiResult<long>.Ok(entity.Id);
    }

    public async Task<ApiResult> UpdateAsync(long id, WorkshopLineUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await _db.WorkshopLines.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (entity is null) return ApiResult.Fail(404, "记录不存在");

        if (request.OrgId.HasValue)                              entity.OrgId        = request.OrgId;
        if (request.OrgName      is not null)                    entity.OrgName       = request.OrgName;
        if (request.WorkshopId   is not null)                    entity.WorkshopId    = request.WorkshopId;
        if (request.WorkshopName is not null)                    entity.WorkshopName  = request.WorkshopName;
        if (request.LineId       is not null)                    entity.LineId        = request.LineId;
        if (request.LineName     is not null)                    entity.LineName      = request.LineName;
        if (request.Remark       is not null)                    entity.Remark        = request.Remark;
        if (request.SortOrder.HasValue)                          entity.SortOrder     = request.SortOrder.Value;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        if (request.DeviceIds is not null)
        {
            var old = _db.WorkshopDevices.Where(x => x.WorkshopLineId == id);
            _db.WorkshopDevices.RemoveRange(old);
            var bindings = request.DeviceIds.Select(did => new EqWorkshopDevice
            { WorkshopLineId = id, DeviceId = did, CreatedAt = DateTime.UtcNow });
            _db.WorkshopDevices.AddRange(bindings);
            await _db.SaveChangesAsync(ct);
        }
        return ApiResult.Ok();
    }

    public async Task<ApiResult> DeleteBatchAsync(List<long> ids, CancellationToken ct = default)
    {
        var entities = await _db.WorkshopLines.Where(x => ids.Contains(x.Id) && !x.IsDeleted).ToListAsync(ct);
        foreach (var e in entities) { e.IsDeleted = true; e.UpdatedAt = DateTime.UtcNow; }
        await _db.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    private static WorkshopLineListItem ToListItem(EqWorkshopLine x, Dictionary<long, List<long>> boundMap)
        => new(x.Id, x.OrgId, x.OrgName, x.WorkshopId, x.WorkshopName,
               x.LineId, x.LineName, x.Remark, x.SortOrder, x.CreatedBy,
               x.CreatedAt, x.UpdatedAt,
               boundMap.TryGetValue(x.Id, out var ids) ? ids : new());
}
