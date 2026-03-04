using HumesMES.Domain.Entities.System;

namespace HumesMES.Domain.Repositories;

/// <summary>用户仓储 —— 扩展业务专用方法</summary>
public interface IUserRepository : IRepository<SysUser>
{
    Task<SysUser?> GetByUserNameAsync(string userName, CancellationToken ct = default);
    Task<bool> IsUserNameExistsAsync(string userName, long? excludeId = null, CancellationToken ct = default);
    Task<bool> IsJobNumberExistsAsync(string jobNumber, long? excludeId = null, CancellationToken ct = default);
}

/// <summary>组织仓储</summary>
public interface IOrgRepository : IRepository<SysOrg>
{
    Task<bool> HasChildrenAsync(IEnumerable<long> ids, CancellationToken ct = default);
    Task<Dictionary<long, string>> GetNameMapAsync(IEnumerable<long> ids, CancellationToken ct = default);
}

/// <summary>角色仓储</summary>
public interface IRoleRepository : IRepository<SysRole>
{
    Task<bool> IsRoleCodeExistsAsync(string roleCode, long? excludeId = null, CancellationToken ct = default);
    Task<List<SysRole>> GetAllEnabledAsync(CancellationToken ct = default);
}

/// <summary>部门仓储</summary>
public interface IDeptRepository : IRepository<SysDept>
{
    Task<bool> IsDeptCodeExistsAsync(string deptCode, long? excludeId = null, CancellationToken ct = default);
    Task<List<SysDept>> GetAllOrderedAsync(CancellationToken ct = default);
}

/// <summary>班次仓储</summary>
public interface IShiftRepository : IRepository<SysShift>
{
    Task<bool> IsShiftCodeExistsAsync(string shiftCode, long? excludeId = null, CancellationToken ct = default);
}
