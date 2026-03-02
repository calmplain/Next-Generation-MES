using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Humes.WebApi.Common;
using Humes.WebApi.Data;
using Humes.WebApi.Entities;
using Humes.WebApi.Models;

namespace Humes.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizationController : ControllerBase
{
    private readonly MesDbContext _db;

    public OrganizationController(MesDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ApiResult<PagedResult<OrgListItemDto>>> List([FromQuery] OrgQueryDto query, CancellationToken ct)
    {
        var q = _db.SysOrganizations.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.OrgId))
            q = q.Where(x => x.OrgId.Contains(query.OrgId));

        if (!string.IsNullOrWhiteSpace(query.OrgName))
            q = q.Where(x => x.OrgFullName.Contains(query.OrgName) ||
                             (x.OrgShortName != null && x.OrgShortName.Contains(query.OrgName)));

        if (!string.IsNullOrWhiteSpace(query.OrgType))
            q = q.Where(x => x.OrgType == query.OrgType);

        var total = await q.CountAsync(ct);

        var items = await q
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new OrgListItemDto
            {
                Id = x.Id,
                OrgId = x.OrgId,
                OrgFullName = x.OrgFullName,
                OrgShortName = x.OrgShortName,
                OrgType = x.OrgType,
                ParentId = x.ParentId,
                IsEnabled = x.IsEnabled,
                ContactPerson = x.ContactPerson,
                Phone = x.Phone,
                Email = x.Email,
                Tags = x.Tags,
                Description = x.Description,
                SortOrder = x.SortOrder,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(ct);

        var parentIds = items.Where(x => x.ParentId.HasValue).Select(x => x.ParentId!.Value).Distinct().ToList();
        if (parentIds.Count > 0)
        {
            var parentMap = await _db.SysOrganizations
                .Where(x => parentIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.OrgShortName ?? x.OrgFullName, ct);

            foreach (var item in items)
            {
                if (item.ParentId.HasValue && parentMap.TryGetValue(item.ParentId.Value, out var name))
                    item.ParentName = name;
            }
        }

        return ApiResult<PagedResult<OrgListItemDto>>.Ok(new PagedResult<OrgListItemDto>
        {
            Items = items,
            Total = total,
            Page = query.Page,
            PageSize = query.PageSize
        });
    }

    [HttpGet("{id:long}")]
    public async Task<ApiResult<OrgListItemDto>> GetById(long id, CancellationToken ct)
    {
        var entity = await _db.SysOrganizations.FindAsync(new object[] { id }, ct);
        if (entity == null)
            return ApiResult<OrgListItemDto>.Fail(404, "组织不存在");

        string? parentName = null;
        if (entity.ParentId.HasValue)
        {
            var parent = await _db.SysOrganizations.FindAsync(new object[] { entity.ParentId.Value }, ct);
            parentName = parent?.OrgShortName ?? parent?.OrgFullName;
        }

        return ApiResult<OrgListItemDto>.Ok(new OrgListItemDto
        {
            Id = entity.Id,
            OrgId = entity.OrgId,
            OrgFullName = entity.OrgFullName,
            OrgShortName = entity.OrgShortName,
            OrgType = entity.OrgType,
            ParentId = entity.ParentId,
            ParentName = parentName,
            IsEnabled = entity.IsEnabled,
            ContactPerson = entity.ContactPerson,
            Phone = entity.Phone,
            Email = entity.Email,
            Tags = entity.Tags,
            Description = entity.Description,
            SortOrder = entity.SortOrder,
            CreatedBy = entity.CreatedBy,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        });
    }

    [HttpPost]
    public async Task<ApiResult<OrgListItemDto>> Create([FromBody] OrgCreateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.OrgId))
            return ApiResult<OrgListItemDto>.Fail(400, "组织ID不能为空");
        if (string.IsNullOrWhiteSpace(dto.OrgFullName))
            return ApiResult<OrgListItemDto>.Fail(400, "组织全称不能为空");

        var exists = await _db.SysOrganizations.AnyAsync(x => x.OrgId == dto.OrgId, ct);
        if (exists)
            return ApiResult<OrgListItemDto>.Fail(400, $"组织ID '{dto.OrgId}' 已存在");

        if (dto.ParentId.HasValue)
        {
            var parentExists = await _db.SysOrganizations.AnyAsync(x => x.Id == dto.ParentId.Value, ct);
            if (!parentExists)
                return ApiResult<OrgListItemDto>.Fail(400, "上级组织不存在");
        }

        var entity = new SysOrganization
        {
            OrgId = dto.OrgId,
            OrgFullName = dto.OrgFullName,
            OrgShortName = dto.OrgShortName,
            OrgType = dto.OrgType,
            ParentId = dto.ParentId,
            IsEnabled = dto.IsEnabled,
            ContactPerson = dto.ContactPerson,
            Phone = dto.Phone,
            Email = dto.Email,
            Tags = dto.Tags,
            Description = dto.Description,
            SortOrder = dto.SortOrder,
            CreatedBy = "admin",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.SysOrganizations.Add(entity);
        await _db.SaveChangesAsync(ct);

        return ApiResult<OrgListItemDto>.Ok(new OrgListItemDto
        {
            Id = entity.Id,
            OrgId = entity.OrgId,
            OrgFullName = entity.OrgFullName,
            OrgShortName = entity.OrgShortName,
            OrgType = entity.OrgType,
            ParentId = entity.ParentId,
            IsEnabled = entity.IsEnabled,
            ContactPerson = entity.ContactPerson,
            Phone = entity.Phone,
            Email = entity.Email,
            Tags = entity.Tags,
            Description = entity.Description,
            SortOrder = entity.SortOrder,
            CreatedBy = entity.CreatedBy,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        }, "创建成功");
    }

    [HttpPut("{id:long}")]
    public async Task<ApiResult<OrgListItemDto>> Update(long id, [FromBody] OrgUpdateDto dto, CancellationToken ct)
    {
        var entity = await _db.SysOrganizations.FindAsync(new object[] { id }, ct);
        if (entity == null)
            return ApiResult<OrgListItemDto>.Fail(404, "组织不存在");

        if (string.IsNullOrWhiteSpace(dto.OrgFullName))
            return ApiResult<OrgListItemDto>.Fail(400, "组织全称不能为空");

        if (dto.OrgId != entity.OrgId)
        {
            var dupExists = await _db.SysOrganizations.AnyAsync(x => x.OrgId == dto.OrgId && x.Id != id, ct);
            if (dupExists)
                return ApiResult<OrgListItemDto>.Fail(400, $"组织ID '{dto.OrgId}' 已被使用");
        }

        if (dto.ParentId.HasValue && dto.ParentId.Value == id)
            return ApiResult<OrgListItemDto>.Fail(400, "上级组织不能是自身");

        entity.OrgId = dto.OrgId;
        entity.OrgFullName = dto.OrgFullName;
        entity.OrgShortName = dto.OrgShortName;
        entity.OrgType = dto.OrgType;
        entity.ParentId = dto.ParentId;
        entity.IsEnabled = dto.IsEnabled;
        entity.ContactPerson = dto.ContactPerson;
        entity.Phone = dto.Phone;
        entity.Email = dto.Email;
        entity.Tags = dto.Tags;
        entity.Description = dto.Description;
        entity.SortOrder = dto.SortOrder;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return ApiResult<OrgListItemDto>.Ok(new OrgListItemDto
        {
            Id = entity.Id,
            OrgId = entity.OrgId,
            OrgFullName = entity.OrgFullName,
            OrgShortName = entity.OrgShortName,
            OrgType = entity.OrgType,
            ParentId = entity.ParentId,
            IsEnabled = entity.IsEnabled,
            ContactPerson = entity.ContactPerson,
            Phone = entity.Phone,
            Email = entity.Email,
            Tags = entity.Tags,
            Description = entity.Description,
            SortOrder = entity.SortOrder,
            CreatedBy = entity.CreatedBy,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        }, "更新成功");
    }

    [HttpDelete]
    public async Task<ApiResult> DeleteBatch([FromBody] List<long> ids, CancellationToken ct)
    {
        if (ids == null || ids.Count == 0)
            return ApiResult.Fail(400, "请选择要删除的组织");

        var entities = await _db.SysOrganizations.Where(x => ids.Contains(x.Id)).ToListAsync(ct);

        var hasChildren = await _db.SysOrganizations
            .AnyAsync(x => x.ParentId.HasValue && ids.Contains(x.ParentId.Value), ct);
        if (hasChildren)
            return ApiResult.Fail(400, "所选组织中存在下级组织，请先删除下级");

        foreach (var e in entities)
        {
            e.IsDeleted = true;
            e.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return ApiResult.Ok($"成功删除 {entities.Count} 个组织");
    }

    [HttpGet("all")]
    public async Task<ApiResult<List<OrgListItemDto>>> All(CancellationToken ct)
    {
        var items = await _db.SysOrganizations
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
            .Select(x => new OrgListItemDto
            {
                Id = x.Id,
                OrgId = x.OrgId,
                OrgFullName = x.OrgFullName,
                OrgShortName = x.OrgShortName,
                OrgType = x.OrgType,
                ParentId = x.ParentId,
                IsEnabled = x.IsEnabled
            })
            .ToListAsync(ct);

        return ApiResult<List<OrgListItemDto>>.Ok(items);
    }
}
