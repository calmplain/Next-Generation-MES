using HumesMES.Application.Common;
using HumesMES.Application.DTOs.Auth;
using HumesMES.Application.DTOs.User;
using HumesMES.Application.DTOs.Org;
using HumesMES.Application.DTOs.Role;
using HumesMES.Application.DTOs.Dept;
using HumesMES.Application.DTOs.Shift;
using HumesMES.Application.DTOs.Equipment;

namespace HumesMES.Application.Services.Interfaces;

public interface IAuthService
{
    Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

public interface IUserService
{
    Task<ApiResult<PagedResult<UserListItem>>> GetPagedAsync(UserQuery query, CancellationToken ct = default);
    Task<ApiResult<long>>                     CreateAsync(UserCreateRequest request, CancellationToken ct = default);
    Task<ApiResult>                           UpdateAsync(long id, UserUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                           DeleteBatchAsync(BatchIdsRequest request, CancellationToken ct = default);
    Task<ApiResult>                           BatchCertifyAsync(BatchIdsRequest request, CancellationToken ct = default);
    Task<ApiResult>                           ResetPasswordAsync(long id, ResetPasswordRequest request, CancellationToken ct = default);
    Task<ApiResult>                           UpdateAvatarAsync(long id, string avatarUrl, CancellationToken ct = default);
}

public interface IOrgService
{
    Task<ApiResult<PagedResult<OrgListItem>>> GetPagedAsync(OrgQuery query, CancellationToken ct = default);
    Task<ApiResult<OrgListItem>>             GetByIdAsync(long id, CancellationToken ct = default);
    Task<ApiResult<OrgListItem>>             CreateAsync(OrgCreateRequest request, CancellationToken ct = default);
    Task<ApiResult<OrgListItem>>             UpdateAsync(long id, OrgUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                          DeleteBatchAsync(List<long> ids, CancellationToken ct = default);
    Task<ApiResult<List<OrgListItem>>>       GetAllAsync(CancellationToken ct = default);
}

public interface IRoleService
{
    Task<ApiResult<PagedResult<RoleListItem>>>  GetPagedAsync(RoleQuery query, CancellationToken ct = default);
    Task<ApiResult<List<RoleSimpleItem>>>       GetAllAsync(CancellationToken ct = default);
    Task<ApiResult<long>>                       CreateAsync(RoleCreateRequest request, CancellationToken ct = default);
    Task<ApiResult>                             UpdateAsync(long id, RoleUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                             SetPermissionsAsync(long id, SetPermissionsRequest request, CancellationToken ct = default);
    Task<ApiResult>                             DeleteBatchAsync(List<long> ids, CancellationToken ct = default);
}

public interface IDeptService
{
    Task<ApiResult<List<DeptTreeNode>>> GetTreeAsync(CancellationToken ct = default);
    Task<ApiResult<PagedResult<DeptListItem>>> GetPagedAsync(DeptQuery query, CancellationToken ct = default);
    Task<ApiResult<long>>               CreateAsync(DeptCreateRequest request, CancellationToken ct = default);
    Task<ApiResult>                     UpdateAsync(long id, DeptUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                     DeleteBatchAsync(List<long> ids, CancellationToken ct = default);
}

public interface IShiftService
{
    Task<ApiResult<PagedResult<ShiftListItem>>> GetPagedAsync(ShiftQuery query, CancellationToken ct = default);
    Task<ApiResult<long>>                       CreateAsync(ShiftCreateRequest request, CancellationToken ct = default);
    Task<ApiResult>                             UpdateAsync(long id, ShiftUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                             DeleteBatchAsync(List<long> ids, CancellationToken ct = default);
}

public interface IEquipOrgService
{
    Task<ApiResult<List<WorkshopTreeNode>>>        GetTreeAsync(long? orgId, CancellationToken ct = default);
    Task<ApiResult<PagedResult<WorkshopLineListItem>>> GetPagedAsync(WorkshopLineQuery query, CancellationToken ct = default);
    Task<ApiResult<WorkshopLineListItem>>          GetByIdAsync(long id, CancellationToken ct = default);
    Task<ApiResult<long>>                          CreateAsync(WorkshopLineCreateRequest request, CancellationToken ct = default);
    Task<ApiResult>                                UpdateAsync(long id, WorkshopLineUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                                DeleteBatchAsync(List<long> ids, CancellationToken ct = default);
}

public interface IEquipDeviceService
{
    Task<ApiResult<PagedResult<DeviceListItem>>>  GetPagedAsync(DeviceQuery query, CancellationToken ct = default);
    Task<ApiResult<List<DeviceSimpleItem>>>       GetAllSimpleAsync(CancellationToken ct = default);
    Task<ApiResult<long>>                         CreateAsync(DeviceCreateRequest request, CancellationToken ct = default);
    Task<ApiResult>                               UpdateAsync(long id, DeviceUpdateRequest request, CancellationToken ct = default);
    Task<ApiResult>                               DeleteBatchAsync(List<long> ids, CancellationToken ct = default);
    Task<ApiResult>                               UpdateImageAsync(long id, string imgUrl, CancellationToken ct = default);
    Task<ApiResult<List<ToolPositionItem>>>        GetToolsAsync(long deviceId, CancellationToken ct = default);
    Task<ApiResult<long>>                          SaveToolAsync(long deviceId, long? toolId, ToolPositionSaveRequest request, CancellationToken ct = default);
    Task<ApiResult>                               DeleteToolAsync(long toolId, CancellationToken ct = default);
}
