using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Org;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.System;
using HumesMES.Domain.Repositories;

namespace HumesMES.Application.Services;

public class OrgService(IOrgRepository repo) : IOrgService
{
    public async Task<ApiResult<PagedResult<OrgListItem>>> GetPagedAsync(OrgQuery query, CancellationToken ct = default)
    {
        var q = repo.Query().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(query.OrgId))   q = q.Where(x => x.OrgId.Contains(query.OrgId));
        if (!string.IsNullOrWhiteSpace(query.OrgName)) q = q.Where(x => x.OrgFullName.Contains(query.OrgName));
        if (!string.IsNullOrWhiteSpace(query.OrgType)) q = q.Where(x => x.OrgType == query.OrgType);

        var (items, total) = await repo.GetPagedAsync(q.OrderBy(x => x.SortOrder).ThenBy(x => x.CreatedAt), query.Page, query.PageSize, ct);

        return ApiResult<PagedResult<OrgListItem>>.Ok(new PagedResult<OrgListItem>
        {
            Items = items.Select(ToListItem).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<OrgListItem>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        return entity is null
            ? ApiResult<OrgListItem>.Fail(404, "组织不存在")
            : ApiResult<OrgListItem>.Ok(ToListItem(entity));
    }

    public async Task<ApiResult<OrgListItem>> CreateAsync(OrgCreateRequest request, CancellationToken ct = default)
    {
        if (await repo.AnyAsync(x => !x.IsDeleted && x.OrgId == request.OrgId, ct))
            return ApiResult<OrgListItem>.Fail(400, "组织ID已存在");

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await repo.GetByIdAsync(request.ParentId.Value, ct);
            parentName = parent?.OrgFullName;
        }

        var entity = new SysOrg
        {
            OrgId         = request.OrgId,
            OrgFullName   = request.OrgFullName,
            OrgShortName  = request.OrgShortName,
            OrgType       = request.OrgType,
            ParentId      = request.ParentId,
            ParentName    = parentName,
            ContactPerson = request.ContactPerson,
            Phone         = request.Phone,
            Email         = request.Email,
            Tags          = request.Tags,
            Description   = request.Description,
            IsEnabled     = request.IsEnabled,
            SortOrder     = request.SortOrder,
            CreatedAt     = DateTime.UtcNow,
            UpdatedAt     = DateTime.UtcNow
        };
        await repo.AddAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult<OrgListItem>.Ok(ToListItem(entity));
    }

    public async Task<ApiResult<OrgListItem>> UpdateAsync(long id, OrgUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult<OrgListItem>.Fail(404, "组织不存在");

        if (entity.OrgId != request.OrgId && await repo.AnyAsync(x => !x.IsDeleted && x.OrgId == request.OrgId && x.Id != id, ct))
            return ApiResult<OrgListItem>.Fail(400, "组织ID已存在");

        string? parentName = entity.ParentName;
        if (request.ParentId.HasValue && request.ParentId != entity.ParentId)
        {
            var parent = await repo.GetByIdAsync(request.ParentId.Value, ct);
            parentName = parent?.OrgFullName;
        }

        entity.OrgId         = request.OrgId;
        entity.OrgFullName   = request.OrgFullName;
        entity.OrgShortName  = request.OrgShortName;
        entity.OrgType       = request.OrgType;
        entity.ParentId      = request.ParentId;
        entity.ParentName    = request.ParentId.HasValue ? parentName : null;
        entity.ContactPerson = request.ContactPerson;
        entity.Phone         = request.Phone;
        entity.Email         = request.Email;
        entity.Tags          = request.Tags;
        entity.Description   = request.Description;
        entity.IsEnabled     = request.IsEnabled;
        entity.SortOrder     = request.SortOrder;
        entity.UpdatedAt     = DateTime.UtcNow;

        await repo.UpdateAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult<OrgListItem>.Ok(ToListItem(entity));
    }

    public async Task<ApiResult> DeleteBatchAsync(List<long> ids, CancellationToken ct = default)
    {
        if (await repo.HasChildrenAsync(ids, ct))
            return ApiResult.Fail(400, "存在子组织，请先删除子组织");

        foreach (var id in ids)
        {
            var entity = await repo.GetByIdAsync(id, ct);
            if (entity is not null) await repo.SoftDeleteAsync(entity, ct);
        }
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult<List<OrgListItem>>> GetAllAsync(CancellationToken ct = default)
    {
        var q = repo.Query().Where(x => !x.IsDeleted && x.IsEnabled).OrderBy(x => x.SortOrder);
        var (items, _) = await repo.GetPagedAsync(q, 1, 10000, ct);
        return ApiResult<List<OrgListItem>>.Ok(items.Select(ToListItem).ToList());
    }

    private static OrgListItem ToListItem(SysOrg x) => new(
        x.Id, x.OrgId, x.OrgFullName, x.OrgShortName, x.OrgType,
        x.ParentId, x.ParentName, x.IsEnabled,
        x.ContactPerson, x.Phone, x.Email, x.Tags, x.Description,
        x.SortOrder, x.CreatedBy, x.CreatedAt, x.UpdatedAt);
}
