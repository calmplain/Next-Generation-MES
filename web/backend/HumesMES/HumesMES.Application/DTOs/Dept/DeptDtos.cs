namespace HumesMES.Application.DTOs.Dept;

public record DeptQuery(
    string? DeptName, string? PostName, long? ParentId,
    string? DeptType, int Page = 1, int PageSize = 20);

public record DeptCreateRequest(
    string DeptCode, string DeptName, long? ParentId,
    string? DeptType, long? OrgId, string? OrgName,
    string? Manager, string? PostName, string? Remark,
    int? SortOrder, bool? IsEnabled);

public record DeptUpdateRequest(
    string? DeptCode, string? DeptName, long? ParentId,
    string? DeptType, long? OrgId, string? OrgName,
    string? Manager, string? PostName, string? Remark,
    int? SortOrder, bool? IsEnabled);

public record DeptListItem(
    long Id, string DeptCode, string DeptName,
    long? ParentId, string? ParentName, string DeptType,
    string? Manager, string? PostName, long? OrgId, string? OrgName,
    string? Remark, bool IsEnabled,
    string? CreatedBy, DateTime CreatedAt, DateTime UpdatedAt);

public record DeptTreeNode(
    long Id, long? ParentId, string DeptCode, string DeptName,
    string DeptType, string? PostName, bool IsEnabled,
    List<DeptTreeNode> Children);
