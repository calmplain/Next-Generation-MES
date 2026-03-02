using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Humes.WebApi.Entities.System;

[Table("sys_role")]
public class SysRole
{
    [Key][Column("id")] public long Id { get; set; }
    [Required][Column("role_code")][MaxLength(32)] public string RoleCode   { get; set; } = "";
    [Required][Column("role_name")][MaxLength(64)] public string RoleName   { get; set; } = "";
    [Column("description")]                        public string? Description { get; set; }
    [Column("is_enabled")]                         public bool   IsEnabled  { get; set; } = true;
    [Column("sort_order")]                         public int    SortOrder  { get; set; }
    [Column("created_by")][MaxLength(64)]          public string? CreatedBy { get; set; }
    [Column("created_at")]                         public DateTime CreatedAt { get; set; }
    [Column("updated_at")]                         public DateTime UpdatedAt { get; set; }
    [Column("is_deleted")]                         public bool   IsDeleted  { get; set; }
}
