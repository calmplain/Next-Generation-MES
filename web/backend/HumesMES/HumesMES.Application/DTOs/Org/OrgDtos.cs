namespace HumesMES.Application.DTOs.Org;

public record OrgQuery(
    string? OrgId, string? OrgName, string? OrgType,
    int Page = 1, int PageSize = 20);

public record OrgCreateRequest(
    string  OrgId, string OrgFullName, string? OrgShortName,
    string  OrgType, long? ParentId, bool IsEnabled,
    string? ContactPerson, string? Phone, string? Email,
    string? Tags, string? Description, int SortOrder);

public record OrgUpdateRequest(
    string  OrgId, string OrgFullName, string? OrgShortName,
    string  OrgType, long? ParentId, bool IsEnabled,
    string? ContactPerson, string? Phone, string? Email,
    string? Tags, string? Description, int SortOrder);

public record OrgListItem(
    long    Id, string OrgId, string OrgFullName, string? OrgShortName,
    string  OrgType, long? ParentId, string? ParentName, bool IsEnabled,
    string? ContactPerson, string? Phone, string? Email,
    string? Tags, string? Description, int SortOrder,
    string? CreatedBy, DateTime CreatedAt, DateTime UpdatedAt);
