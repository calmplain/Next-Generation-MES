namespace Humes.WebApi.Models;

public class UserQueryDto
{
    public string? EmployeeNo { get; set; }
    public string? RealName { get; set; }
    public string? DeptName { get; set; }
    public string? Role { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class UserCreateDto
{
    public string EmployeeNo { get; set; } = string.Empty;
    public string Account { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string RealName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string Gender { get; set; } = "male";
    public string Role { get; set; } = "operator";
    public string Status { get; set; } = "active";
    public long? DeptId { get; set; }
    public string? DeptName { get; set; }
    public string? LineName { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }
    public string? PostCert { get; set; }
    public DateTime? HireDate { get; set; }
    public string? ScheduleType { get; set; }
    public string? Remark { get; set; }
}

public class UserUpdateDto : UserCreateDto
{
    public long Id { get; set; }
}

public class UserChangePwdDto
{
    public long Id { get; set; }
    public string NewPassword { get; set; } = string.Empty;
}

public class UserListItemDto
{
    public long Id { get; set; }
    public string EmployeeNo { get; set; } = string.Empty;
    public string Account { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public long? DeptId { get; set; }
    public string? DeptName { get; set; }
    public string? LineName { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }
    public string? PostCert { get; set; }
    public DateTime? HireDate { get; set; }
    public string? ScheduleType { get; set; }
    public string? Remark { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
