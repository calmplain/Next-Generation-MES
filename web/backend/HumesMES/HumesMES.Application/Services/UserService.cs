using HumesMES.Application.Common;
using HumesMES.Application.DTOs.User;
using HumesMES.Application.Services.Interfaces;
using HumesMES.Domain.Entities.System;
using HumesMES.Domain.Repositories;

namespace HumesMES.Application.Services;

public class UserService(IUserRepository repo, IPasswordHasher hasher) : IUserService
{
    public async Task<ApiResult<PagedResult<UserListItem>>> GetPagedAsync(UserQuery query, CancellationToken ct = default)
    {
        var q = repo.Query().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(query.JobNumber))  q = q.Where(x => x.JobNumber!.Contains(query.JobNumber));
        if (!string.IsNullOrWhiteSpace(query.RealName))   q = q.Where(x => x.RealName!.Contains(query.RealName));
        if (!string.IsNullOrWhiteSpace(query.DeptName))   q = q.Where(x => x.DeptName!.Contains(query.DeptName));
        if (!string.IsNullOrWhiteSpace(query.Role))       q = q.Where(x => x.Role == query.Role);
        if (query.IsEnabled.HasValue)                     q = q.Where(x => x.IsEnabled == query.IsEnabled.Value);

        var (items, total) = await repo.GetPagedAsync(q.OrderByDescending(x => x.CreatedAt), query.Page, query.PageSize, ct);

        return ApiResult<PagedResult<UserListItem>>.Ok(new PagedResult<UserListItem>
        {
            Items = items.Select(ToListItem).ToList(),
            Total = total, Page = query.Page, PageSize = query.PageSize
        });
    }

    public async Task<ApiResult<long>> CreateAsync(UserCreateRequest request, CancellationToken ct = default)
    {
        if (await repo.IsUserNameExistsAsync(request.UserName, null, ct))
            return ApiResult<long>.Fail(400, "用户名已存在");
        if (!string.IsNullOrWhiteSpace(request.JobNumber) && await repo.IsJobNumberExistsAsync(request.JobNumber, null, ct))
            return ApiResult<long>.Fail(400, "工号已存在");

        var entity = new SysUser
        {
            UserName         = request.UserName,
            PasswordHash     = hasher.Hash(request.Password),
            RealName         = request.RealName,
            JobNumber        = request.JobNumber,
            Role             = request.Role ?? "operator",
            Gender           = request.Gender ?? "male",
            Phone            = request.Phone,
            DeptName         = request.DeptName,
            ProductionLine   = request.ProductionLine,
            EmergencyContact = request.EmergencyContact,
            CertStatus       = request.CertStatus ?? "none",
            HireDate         = request.HireDate,
            ScheduleType     = request.ScheduleType,
            Remark           = request.Remark,
            IsEnabled        = request.IsEnabled ?? true,
            CreatedAt        = DateTime.UtcNow,
            UpdatedAt        = DateTime.UtcNow
        };
        await repo.AddAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult<long>.Ok(entity.Id);
    }

    public async Task<ApiResult> UpdateAsync(long id, UserUpdateRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "用户不存在");

        if (!string.IsNullOrWhiteSpace(request.JobNumber) && request.JobNumber != entity.JobNumber
            && await repo.IsJobNumberExistsAsync(request.JobNumber, id, ct))
            return ApiResult.Fail(400, "工号已存在");

        if (request.RealName          is not null) entity.RealName         = request.RealName;
        if (request.JobNumber         is not null) entity.JobNumber        = request.JobNumber;
        if (request.Role              is not null) entity.Role             = request.Role;
        if (request.Gender            is not null) entity.Gender           = request.Gender;
        if (request.Phone             is not null) entity.Phone            = request.Phone;
        if (request.DeptName          is not null) entity.DeptName         = request.DeptName;
        if (request.ProductionLine    is not null) entity.ProductionLine   = request.ProductionLine;
        if (request.EmergencyContact  is not null) entity.EmergencyContact = request.EmergencyContact;
        if (request.CertStatus        is not null) entity.CertStatus       = request.CertStatus;
        if (request.HireDate.HasValue)             entity.HireDate         = request.HireDate;
        if (request.ScheduleType      is not null) entity.ScheduleType     = request.ScheduleType;
        if (request.Remark            is not null) entity.Remark           = request.Remark;
        if (request.IsEnabled.HasValue)            entity.IsEnabled        = request.IsEnabled.Value;
        entity.UpdatedAt = DateTime.UtcNow;

        await repo.UpdateAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> DeleteBatchAsync(BatchIdsRequest request, CancellationToken ct = default)
    {
        foreach (var id in request.Ids)
        {
            var entity = await repo.GetByIdAsync(id, ct);
            if (entity is not null)
            {
                await repo.SoftDeleteAsync(entity, ct);
            }
        }
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> BatchCertifyAsync(BatchIdsRequest request, CancellationToken ct = default)
    {
        foreach (var id in request.Ids)
        {
            var entity = await repo.GetByIdAsync(id, ct);
            if (entity is not null)
            {
                entity.CertStatus = "certified";
                entity.UpdatedAt  = DateTime.UtcNow;
                await repo.UpdateAsync(entity, ct);
            }
        }
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> ResetPasswordAsync(long id, ResetPasswordRequest request, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "用户不存在");

        entity.PasswordHash = hasher.Hash(request.NewPassword);
        entity.UpdatedAt    = DateTime.UtcNow;
        await repo.UpdateAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    public async Task<ApiResult> UpdateAvatarAsync(long id, string avatarUrl, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct);
        if (entity is null) return ApiResult.Fail(404, "用户不存在");

        entity.Avatar    = avatarUrl;
        entity.UpdatedAt = DateTime.UtcNow;
        await repo.UpdateAsync(entity, ct);
        await repo.SaveChangesAsync(ct);
        return ApiResult.Ok();
    }

    private static UserListItem ToListItem(SysUser x) => new(
        x.Id, x.UserName, x.RealName, x.JobNumber, x.Role, x.Gender, x.Phone, x.Avatar,
        x.DeptName, x.ProductionLine, x.EmergencyContact, x.CertStatus,
        x.HireDate, x.ScheduleType, x.Remark, x.IsEnabled,
        x.CreatedBy, x.CreatedAt, x.UpdatedAt);
}
