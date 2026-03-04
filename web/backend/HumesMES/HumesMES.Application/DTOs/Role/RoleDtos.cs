namespace HumesMES.Application.DTOs.Role;

public record RoleQuery(
    string? RoleCode, string? RoleName, string? RoleType,
    bool? IsEnabled, int Page = 1, int PageSize = 20);

public record RoleCreateRequest(
    string RoleCode, string RoleName, string? RoleType,
    string? Permissions, string? Description, string? Remark,
    bool? IsEnabled, int? SortOrder);

public record RoleUpdateRequest(
    string? RoleCode, string? RoleName, string? RoleType,
    string? Permissions, string? Description, string? Remark,
    bool? IsEnabled, int? SortOrder);

public record SetPermissionsRequest(string? Permissions);

public record RoleListItem(
    long Id, string RoleCode, string RoleName, string RoleType,
    string? Permissions, string? Description, string? Remark,
    bool IsEnabled, int SortOrder,
    string? CreatedBy, DateTime CreatedAt, DateTime UpdatedAt);

public record RoleSimpleItem(long Id, string RoleCode, string RoleName, string RoleType);
