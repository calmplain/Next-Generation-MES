using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Role;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.System;
using HumesMES.Domain.Repositories;

namespace HumesMES.Application.Services;

public class RoleService(IRoleRepository repo) : IRoleService
{
    public async Task<ApiResult<PagedResult<RoleListItem>>> GetPagedAsync(RoleQuery query, CancellationToken ct = default)
    {
        var q = repo.Query().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(query.RoleCode)) q = q.Where(x => x.RoleCode.Contains(query.RoleCode));
        if (!string.IsNullOrWhiteSpace(query.RoleName)) q = q.Where(x => x.RoleName.Contains(query.RoleName));
        if (!string.IsNullOrWhiteSpace(query.RoleType)) q = q.Where(x => x.RoleType == query.RoleType);
        if (query.IsEnabled.HasValue)                   q = q.Where(x => x.IsEnabled == query.IsEnabled.Value);

        var (items, total) = await repo.GetPagedAsync(q.OrderBy(x => x.SortOrder), query.Page, query.PageSize, ct);
        return ApiResult<PagedResult<RoleListItem>>.Ok(new PagedResult<RoleListItem>
        {
            Items = items.Select(ToListItem).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<List<RoleSimpleItem>>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await repo.GetAllEnabledAsync(ct);
        return ApiResult<List<RoleSimpleItem>>.Ok(
            list.Select(x => new RoleSimpleItem(x.Id, x.RoleCode, x.RoleName, x.RoleType)).ToList());
    }

    public async Task<ApiResult<long>> CreateAsync(RoleCreateRequest request, CancellationToken ct = default)
    {
        if (await repo.IsRoleCodeExistsAsync(request.RoleCode, null, ct))
            return ApiResult<long>.Fail(400, "角色ID已存在");

        var entity = new SysRole
        {
            RoleCode    = request.RoleCode,
            RoleName    = request.RoleName,
            RoleType    = request.RoleType ?? "business",
            Permissions = request.Permissions,
            Description = request.Description,
            Remark      = request.Remark,
            IsEnabled   = request.IsEnabled ?? true,
            SortOrder   = request.SortOrder ?? 0,
            CreatedAt   = DateTime.UtcNow,
            UpdatedAt   = DateTime.UtcNow
        };
        await repo.AddAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult<long>.Ok(entity.Id);
    }

    public async Task<ApiResult> UpdateAsync(long id, RoleUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "角色不存在");

        if (!string.IsNullOrWhiteSpace(request.RoleCode) && request.RoleCode != entity.RoleCode
            && await repo.IsRoleCodeExistsAsync(request.RoleCode, id, ct))
            return ApiResult.Fail(400, "角色ID已存在");

        if (request.RoleCode    is not null) entity.RoleCode    = request.RoleCode;
        if (request.RoleName    is not null) entity.RoleName    = request.RoleName;
        if (request.RoleType    is not null) entity.RoleType    = request.RoleType;
        if (request.Permissions is not null) entity.Permissions = request.Permissions;
        if (request.Description is not null) entity.Description = request.Description;
        if (request.Remark      is not null) entity.Remark      = request.Remark;
        if (request.IsEnabled.HasValue)      entity.IsEnabled   = request.IsEnabled.Value;
        if (request.SortOrder.HasValue)      entity.SortOrder   = request.SortOrder.Value;
        entity.UpdatedAt = DateTime.UtcNow;

        await repo.UpdateAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> SetPermissionsAsync(long id, SetPermissionsRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "角色不存在");

        entity.Permissions = request.Permissions;
        entity.UpdatedAt   = DateTime.UtcNow;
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

    private static RoleListItem ToListItem(SysRole x) => new(
        x.Id, x.RoleCode, x.RoleName, x.RoleType, x.Permissions,
        x.Description, x.Remark, x.IsEnabled, x.SortOrder,
        x.CreatedBy, x.CreatedAt, x.UpdatedAt);
}
