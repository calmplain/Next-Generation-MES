namespace Humes.WebApi.Models;

public class OrgQueryDto
{
    public string? OrgId { get; set; }
    public string? OrgName { get; set; }
    public string? OrgType { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class OrgCreateDto
{
    public string OrgId { get; set; } = string.Empty;
    public string OrgFullName { get; set; } = string.Empty;
    public string? OrgShortName { get; set; }
    public string OrgType { get; set; } = "company";
    public long? ParentId { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Tags { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }
}

public class OrgUpdateDto : OrgCreateDto
{
    public long Id { get; set; }
}

public class OrgListItemDto
{
    public long Id { get; set; }
    public string OrgId { get; set; } = string.Empty;
    public string OrgFullName { get; set; } = string.Empty;
    public string? OrgShortName { get; set; }
    public string OrgType { get; set; } = string.Empty;
    public long? ParentId { get; set; }
    public string? ParentName { get; set; }
    public bool IsEnabled { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Tags { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 0;
}
