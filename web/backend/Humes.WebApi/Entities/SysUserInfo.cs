using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities;

[Table("sys_user_info")]
public class SysUserInfo
{
    [Key] [Column("id")] public long Id { get; set; }
    [Required] [Column("employee_no")] [MaxLength(32)] public string EmployeeNo { get; set; } = string.Empty;
    [Required] [Column("account")] [MaxLength(64)] public string Account { get; set; } = string.Empty;
    [Column("password_hash")] [MaxLength(256)] public string PasswordHash { get; set; } = string.Empty;
    [Required] [Column("real_name")] [MaxLength(64)] public string RealName { get; set; } = string.Empty;
    [Column("avatar")] [MaxLength(512)] public string? Avatar { get; set; }
    [Column("gender")] [MaxLength(8)] public string Gender { get; set; } = "male";
    [Column("role")] [MaxLength(32)] public string Role { get; set; } = "operator";
    [Column("status")] [MaxLength(16)] public string Status { get; set; } = "active";
    [Column("dept_id")] public long? DeptId { get; set; }
    [Column("dept_name")] [MaxLength(200)] public string? DeptName { get; set; }
    [Column("line_name")] [MaxLength(100)] public string? LineName { get; set; }
    [Column("emergency_contact")] [MaxLength(64)] public string? EmergencyContact { get; set; }
    [Column("emergency_phone")] [MaxLength(20)] public string? EmergencyPhone { get; set; }
    [Column("post_cert")] [MaxLength(256)] public string? PostCert { get; set; }
    [Column("hire_date")] public DateTime? HireDate { get; set; }
    [Column("schedule_type")] [MaxLength(32)] public string? ScheduleType { get; set; }
    [Column("remark")] [MaxLength(500)] public string? Remark { get; set; }
    [Column("created_by")] [MaxLength(64)] public string? CreatedBy { get; set; }
    [Column("created_at")] public DateTime CreatedAt { get; set; }
    [Column("updated_at")] public DateTime UpdatedAt { get; set; }
    [Column("is_deleted")] public bool IsDeleted { get; set; }
}
