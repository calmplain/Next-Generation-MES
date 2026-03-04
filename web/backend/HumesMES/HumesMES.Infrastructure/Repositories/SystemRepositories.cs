using HumesMES.Domain.Entities.System;
using HumesMES.Domain.Repositories;
using HumesMES.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HumesMES.Infrastructure.Repositories;

public class UserRepository(SystemDbContext db) : Repository<SysUser>(db), IUserRepository
{
    public Task<SysUser?> GetByUserNameAsync(string userName, CancellationToken ct = default)
        => Set.IgnoreQueryFilters()
              .FirstOrDefaultAsync(x => x.UserName == userName && !x.IsDeleted, ct);

    public Task<bool> IsUserNameExistsAsync(string userName, long? excludeId, CancellationToken ct = default)
        => Set.AnyAsync(x => x.UserName == userName && (!excludeId.HasValue || x.Id != excludeId.Value), ct);

    public Task<bool> IsJobNumberExistsAsync(string jobNumber, long? excludeId, CancellationToken ct = default)
        => Set.AnyAsync(x => x.JobNumber == jobNumber && (!excludeId.HasValue || x.Id != excludeId.Value), ct);
}

public class OrgRepository(SystemDbContext db) : Repository<SysOrg>(db), IOrgRepository
{
    public async Task<bool> HasChildrenAsync(IEnumerable<long> ids, CancellationToken ct = default)
        => await Set.AnyAsync(x => !x.IsDeleted && x.ParentId.HasValue && ids.Contains(x.ParentId!.Value), ct);

    public async Task<Dictionary<long, string>> GetNameMapAsync(IEnumerable<long> ids, CancellationToken ct = default)
        => await Set.Where(x => ids.Contains(x.Id) && !x.IsDeleted)
                    .ToDictionaryAsync(x => x.Id, x => x.OrgFullName, ct);
}

public class RoleRepository(SystemDbContext db) : Repository<SysRole>(db), IRoleRepository
{
    public Task<bool> IsRoleCodeExistsAsync(string roleCode, long? excludeId, CancellationToken ct = default)
        => Set.AnyAsync(x => x.RoleCode == roleCode && (!excludeId.HasValue || x.Id != excludeId.Value), ct);

    public Task<List<SysRole>> GetAllEnabledAsync(CancellationToken ct = default)
        => Set.Where(x => !x.IsDeleted && x.IsEnabled)
              .OrderBy(x => x.SortOrder)
              .ToListAsync(ct);
}

public class DeptRepository(SystemDbContext db) : Repository<SysDept>(db), IDeptRepository
{
    public Task<bool> IsDeptCodeExistsAsync(string deptCode, long? excludeId, CancellationToken ct = default)
        => Set.AnyAsync(x => x.DeptCode == deptCode && (!excludeId.HasValue || x.Id != excludeId.Value), ct);

    public Task<List<SysDept>> GetAllOrderedAsync(CancellationToken ct = default)
        => Set.Where(x => !x.IsDeleted)
              .OrderBy(x => x.SortOrder)
              .ThenBy(x => x.Id)
              .ToListAsync(ct);
}

public class ShiftRepository(SystemDbContext db) : Repository<SysShift>(db), IShiftRepository
{
    public Task<bool> IsShiftCodeExistsAsync(string shiftCode, long? excludeId, CancellationToken ct = default)
        => Set.AnyAsync(x => x.ShiftCode == shiftCode && (!excludeId.HasValue || x.Id != excludeId.Value), ct);
}
