using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Dept;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.System;
using HumesMES.Domain.Repositories;

namespace HumesMES.Application.Services;

public class DeptService(IDeptRepository repo) : IDeptService
{
    public async Task<ApiResult<List<DeptTreeNode>>> GetTreeAsync(CancellationToken ct = default)
    {
        var all = await repo.GetAllOrderedAsync(ct);
        var tree = BuildTree(all, null);
        return ApiResult<List<DeptTreeNode>>.Ok(tree);
    }

    public async Task<ApiResult<PagedResult<DeptListItem>>> GetPagedAsync(DeptQuery query, CancellationToken ct = default)
    {
        var q = repo.Query().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(query.DeptName)) q = q.Where(x => x.DeptName.Contains(query.DeptName));
        if (!string.IsNullOrWhiteSpace(query.PostName)) q = q.Where(x => x.PostName!.Contains(query.PostName));
        if (query.ParentId.HasValue)                    q = q.Where(x => x.ParentId == query.ParentId.Value);
        if (!string.IsNullOrWhiteSpace(query.DeptType)) q = q.Where(x => x.DeptType == query.DeptType);

        var (items, total) = await repo.GetPagedAsync(q.OrderBy(x => x.SortOrder), query.Page, query.PageSize, ct);
        return ApiResult<PagedResult<DeptListItem>>.Ok(new PagedResult<DeptListItem>
        {
            Items = items.Select(ToListItem).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<long>> CreateAsync(DeptCreateRequest request, CancellationToken ct = default)
    {
        if (await repo.IsDeptCodeExistsAsync(request.DeptCode, null, ct))
            return ApiResult<long>.Fail(400, "部门编号已存在");

        string? parentName = null;
        if (request.ParentId.HasValue)
        {
            var parent = await repo.GetByIdAsync(request.ParentId.Value, ct);
            parentName = parent?.DeptName;
        }

        var entity = new SysDept
        {
            DeptCode  = request.DeptCode,
            DeptName  = request.DeptName,
            ParentId  = request.ParentId,
            DeptType  = request.DeptType ?? "dept",
            OrgId     = request.OrgId,
            OrgName   = request.OrgName,
            Manager   = request.Manager,
            PostName  = request.PostName,
            Remark    = request.Remark,
            SortOrder = request.SortOrder ?? 0,
            IsEnabled = request.IsEnabled ?? true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        await repo.AddAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult<long>.Ok(entity.Id);
    }

    public async Task<ApiResult> UpdateAsync(long id, DeptUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "部门不存在");

        if (!string.IsNullOrWhiteSpace(request.DeptCode) && request.DeptCode != entity.DeptCode
            && await repo.IsDeptCodeExistsAsync(request.DeptCode, id, ct))
            return ApiResult.Fail(400, "部门编号已存在");

        if (request.DeptCode  is not null) entity.DeptCode  = request.DeptCode;
        if (request.DeptName  is not null) entity.DeptName  = request.DeptName;
        if (request.ParentId.HasValue)     entity.ParentId  = request.ParentId;
        if (request.DeptType  is not null) entity.DeptType  = request.DeptType;
        if (request.OrgId.HasValue)        entity.OrgId     = request.OrgId;
        if (request.OrgName   is not null) entity.OrgName   = request.OrgName;
        if (request.Manager   is not null) entity.Manager   = request.Manager;
        if (request.PostName  is not null) entity.PostName  = request.PostName;
        if (request.Remark    is not null) entity.Remark    = request.Remark;
        if (request.SortOrder.HasValue)    entity.SortOrder = request.SortOrder.Value;
        if (request.IsEnabled.HasValue)    entity.IsEnabled = request.IsEnabled.Value;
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

    private static List<DeptTreeNode> BuildTree(List<SysDept> all, long? parentId)
        => all.Where(x => x.ParentId == parentId)
              .Select(x => new DeptTreeNode(
                  x.Id, x.ParentId, x.DeptCode, x.DeptName,
                  x.DeptType, x.PostName, x.IsEnabled,
                  BuildTree(all, x.Id)))
              .ToList();

    private static DeptListItem ToListItem(SysDept x) => new(
        x.Id, x.DeptCode, x.DeptName, x.ParentId, null, x.DeptType,
        x.Manager, x.PostName, x.OrgId, x.OrgName, x.Remark, x.IsEnabled,
        x.CreatedBy, x.CreatedAt, x.UpdatedAt);
}
